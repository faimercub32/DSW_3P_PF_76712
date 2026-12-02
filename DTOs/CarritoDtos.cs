using System.ComponentModel.DataAnnotations;

namespace DSW_3P_PF_76712.DTOs;

public record AgregarItemDto(
    [Range(1, int.MaxValue)] int ProductoId,
    [Range(1, int.MaxValue)] int Cantidad);

public record ActualizarItemDto([Range(1, int.MaxValue)] int Cantidad);

public record ItemCarritoDto(int ProductoId, string Nombre, decimal PrecioUnitario, int Cantidad,
    decimal Importe, int StockDisponible, bool Disponible);

public record CarritoDto(int Id, IReadOnlyList<ItemCarritoDto> Items, decimal Subtotal, decimal Envio, decimal Total);
