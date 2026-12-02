using System.ComponentModel.DataAnnotations;
using DSW_3P_PF_76712.Models;

namespace DSW_3P_PF_76712.DTOs;

public record CheckoutDto([Range(1, int.MaxValue)] int DireccionId);
public record ActualizarEstadoDto([EnumDataType(typeof(EstadoPedido))] EstadoPedido Estado);
public record DetallePedidoDto(int ProductoId, string NombreProducto, decimal PrecioUnitario,
    int Cantidad, decimal Importe);

public record PedidoDto(int Id, int UsuarioId, string Folio, EstadoPedido Estado, DateTimeOffset Fecha,
    string DireccionEnvio, decimal Subtotal, decimal Envio, decimal Total, IReadOnlyList<DetallePedidoDto> Detalles);

public record EstadoResumenDto(EstadoPedido Estado, int Cantidad);
public record ResumenPedidosDto(int TotalPedidos, decimal TotalVentas, IReadOnlyList<EstadoResumenDto> PorEstado);
