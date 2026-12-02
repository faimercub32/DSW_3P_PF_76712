using DSW_3P_PF_76712.DTOs;
using DSW_3P_PF_76712.Models;
using DSW_3P_PF_76712.Repositories;

namespace DSW_3P_PF_76712.Services;

public class PedidoService(IPedidoRepository repository, ICarritoRepository carritoRepository,
    ICarritoService carritoService, IDireccionService direccionService, IUnidadDeTrabajo unidad) : IPedidoService
{
    public async Task<PedidoDto> CheckoutAsync(int usuarioId, CheckoutDto datos, CancellationToken ct)
    {
        var pedido = await unidad.EnTransaccionAsync(async () =>
        {
            var carrito = await carritoService.ObtenerPropioAsync(usuarioId, ct);
            if (carrito.Items.Count == 0)
                throw new ErrorServicio(TipoError.Conflicto, "El carrito está vacío.");

            var direccion = await direccionService.ObtenerPropiaAsync(usuarioId, datos.DireccionId, ct);
            var detalles = new List<DetallePedido>();
            foreach (var item in carrito.Items)
            {
                var producto = item.Producto;
                ReglasCarrito.ValidarDisponibilidad(producto, item.Cantidad);
                detalles.Add(new DetallePedido
                {
                    ProductoId = producto.Id,
                    NombreProducto = producto.Nombre,
                    PrecioUnitario = producto.Precio,
                    Cantidad = item.Cantidad,
                    Importe = producto.Precio * item.Cantidad
                });
            }

            var (subtotal, envio, total) = ReglasCarrito.CalcularImportes(detalles.Sum(x => x.Importe));
            if (total > 9999999999999999.99m)
                throw new ErrorServicio(TipoError.Conflicto, "El importe excede el máximo permitido para un pedido.");

            var nuevo = new Pedido
            {
                UsuarioId = usuarioId,
                Folio = Guid.NewGuid().ToString("D"),
                Fecha = DateTimeOffset.UtcNow,
                DireccionEnvio = FormatearDireccion(direccion),
                Subtotal = subtotal,
                Envio = envio,
                Total = total,
                Detalles = detalles
            };

            repository.Agregar(nuevo);
            foreach (var item in carrito.Items)
                item.Producto.Stock -= item.Cantidad;

            carritoRepository.EliminarItems(carrito.Items);
            return nuevo;
        }, ct);

        return Mapear(pedido);
    }

    public async Task<IReadOnlyList<PedidoDto>> ListarPropiosAsync(int usuarioId, CancellationToken ct) =>
        (await repository.ListarAsync(usuarioId, null, ct)).Select(Mapear).ToList();

    public async Task<PedidoDto> ObtenerPropioAsync(int usuarioId, int id, CancellationToken ct) =>
        Mapear(await ObtenerPedidoAsync(id, usuarioId, ct));

    public Task<PedidoDto> CancelarPropioAsync(int usuarioId, int id, CancellationToken ct) =>
        unidad.EnTransaccionAsync(async () =>
        {
            var pedido = await ObtenerPedidoAsync(id, usuarioId, ct);
            Cancelar(pedido, administrador: false);
            return Mapear(pedido);
        }, ct);

    public async Task<IReadOnlyList<PedidoDto>> ListarAdministracionAsync(EstadoPedido? estado, CancellationToken ct) =>
        (await repository.ListarAsync(null, estado, ct)).Select(Mapear).ToList();

    public async Task<PedidoDto> ObtenerAdministracionAsync(int id, CancellationToken ct) =>
        Mapear(await ObtenerPedidoAsync(id, null, ct));

    public Task<PedidoDto> ActualizarEstadoAsync(int id, EstadoPedido estado, CancellationToken ct) =>
        unidad.EnTransaccionAsync(async () =>
        {
            var pedido = await ObtenerPedidoAsync(id, null, ct);
            if (estado == EstadoPedido.Cancelado)
            {
                Cancelar(pedido, administrador: true);
                return Mapear(pedido);
            }

            var permitido = (pedido.Estado, estado) switch
            {
                (EstadoPedido.Pendiente, EstadoPedido.Pagado) => true,
                (EstadoPedido.Pagado, EstadoPedido.Enviado) => true,
                (EstadoPedido.Enviado, EstadoPedido.Entregado) => true,
                _ => false
            };
            if (!permitido)
                throw new ErrorServicio(TipoError.Conflicto, "El cambio de estado solicitado no está permitido.");

            pedido.Estado = estado;
            return Mapear(pedido);
        }, ct);

    public async Task<ResumenPedidosDto> ResumenAsync(CancellationToken ct)
    {
        var totales = (await repository.ContarPorEstadoAsync(ct)).ToDictionary(x => x.Estado);
        var porEstado = Enum.GetValues<EstadoPedido>()
            .Select(x => new EstadoResumenDto(x, totales.GetValueOrDefault(x).Cantidad)).ToList();
        var ventas = totales.Values
            .Where(x => x.Estado is EstadoPedido.Pagado or EstadoPedido.Enviado or EstadoPedido.Entregado)
            .Sum(x => x.Importe);

        return new ResumenPedidosDto(porEstado.Sum(x => x.Cantidad), ventas, porEstado);
    }

    private async Task<Pedido> ObtenerPedidoAsync(int id, int? usuarioId, CancellationToken ct)
    {
        var pedido = await repository.ObtenerPorIdAsync(id, ct)
            ?? throw new ErrorServicio(TipoError.NoEncontrado, "No existe el pedido.");
        if (usuarioId.HasValue && pedido.UsuarioId != usuarioId.Value)
            throw new ErrorServicio(TipoError.Prohibido, "El pedido pertenece a otro usuario.");

        return pedido;
    }

    private static void Cancelar(Pedido pedido, bool administrador)
    {
        if (pedido.Estado != EstadoPedido.Pendiente && !(administrador && pedido.Estado == EstadoPedido.Pagado))
            throw new ErrorServicio(TipoError.Conflicto, "El pedido no se puede cancelar desde su estado actual.");

        foreach (var detalle in pedido.Detalles)
        {
            if (detalle.Producto.Stock > int.MaxValue - detalle.Cantidad)
                throw new ErrorServicio(TipoError.Conflicto, "La devolución excede el límite de stock.");

            detalle.Producto.Stock += detalle.Cantidad;
        }

        pedido.Estado = EstadoPedido.Cancelado;
    }

    private static string FormatearDireccion(Direccion x) =>
        string.Join(", ", x.Destinatario, x.Calle, x.Colonia, x.Ciudad, x.Estado, x.CodigoPostal);

    private static PedidoDto Mapear(Pedido x) =>
        new(x.Id, x.UsuarioId, x.Folio, x.Estado, x.Fecha, x.DireccionEnvio, x.Subtotal, x.Envio, x.Total,
            x.Detalles.OrderBy(d => d.ProductoId).Select(d => new DetallePedidoDto(
                d.ProductoId, d.NombreProducto, d.PrecioUnitario, d.Cantidad, d.Importe)).ToList());
}
