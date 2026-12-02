using DSW_3P_PF_76712.DTOs;
using DSW_3P_PF_76712.Models;
using DSW_3P_PF_76712.Repositories;

namespace DSW_3P_PF_76712.Services;

public class CarritoService(ICarritoRepository repository, ICatalogoRepository catalogo,
    IUnidadDeTrabajo unidad) : ICarritoService
{
    public async Task<CarritoDto> ObtenerAsync(int usuarioId, CancellationToken ct) =>
        Mapear(await ObtenerPropioAsync(usuarioId, ct));

    public async Task<Carrito> ObtenerPropioAsync(int usuarioId, CancellationToken ct) =>
        await repository.ObtenerDelUsuarioAsync(usuarioId, ct)
        ?? throw new ErrorServicio(TipoError.NoEncontrado, "No existe el carrito del usuario.");

    public Task<CarritoDto> AgregarAsync(int usuarioId, AgregarItemDto datos, CancellationToken ct) =>
        unidad.EnTransaccionAsync(async () =>
        {
            var carrito = await ObtenerPropioAsync(usuarioId, ct);
            var item = carrito.Items.SingleOrDefault(x => x.ProductoId == datos.ProductoId);
            var producto = item?.Producto ?? await catalogo.ObtenerProductoAsync(datos.ProductoId, ct)
                ?? throw new ErrorServicio(TipoError.NoEncontrado, "No existe el producto.");
            var cantidad = datos.Cantidad + (long)(item?.Cantidad ?? 0);

            ReglasCarrito.ValidarDisponibilidad(producto, cantidad);
            if (item is null)
                carrito.Items.Add(new DetalleCarrito { Producto = producto, ProductoId = producto.Id, Cantidad = (int)cantidad });
            else
                item.Cantidad = (int)cantidad;

            return Mapear(carrito);
        }, ct);

    public Task<CarritoDto> ActualizarAsync(int usuarioId, int productoId, ActualizarItemDto datos, CancellationToken ct) =>
        unidad.EnTransaccionAsync(async () =>
        {
            var carrito = await ObtenerPropioAsync(usuarioId, ct);
            var item = ObtenerItem(carrito, productoId);
            ReglasCarrito.ValidarDisponibilidad(item.Producto, datos.Cantidad);
            item.Cantidad = datos.Cantidad;
            return Mapear(carrito);
        }, ct);

    public Task EliminarAsync(int usuarioId, int productoId, CancellationToken ct) =>
        unidad.EnTransaccionAsync(async () =>
        {
            var carrito = await ObtenerPropioAsync(usuarioId, ct);
            repository.EliminarItem(ObtenerItem(carrito, productoId));
            return true;
        }, ct);

    private static DetalleCarrito ObtenerItem(Carrito carrito, int productoId) =>
        carrito.Items.SingleOrDefault(x => x.ProductoId == productoId)
        ?? throw new ErrorServicio(TipoError.NoEncontrado, "El producto no está en el carrito.");

    private static CarritoDto Mapear(Carrito carrito)
    {
        var items = carrito.Items.OrderBy(x => x.ProductoId).Select(x => new ItemCarritoDto(
            x.ProductoId, x.Producto.Nombre, x.Producto.Precio, x.Cantidad, x.Producto.Precio * x.Cantidad,
            x.Producto.Stock, ReglasCarrito.HayStock(x.Producto, x.Cantidad))).ToList();
        var (subtotal, envio, total) = ReglasCarrito.CalcularImportes(items.Sum(x => x.Importe));
        return new CarritoDto(carrito.Id, items, subtotal, envio, total);
    }
}
