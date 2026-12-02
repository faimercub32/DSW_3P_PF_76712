using DSW_3P_PF_76712.DTOs;
using DSW_3P_PF_76712.Models;

namespace DSW_3P_PF_76712.Services;

public interface ICarritoService
{
    Task<CarritoDto> ObtenerAsync(int usuarioId, CancellationToken ct);
    Task<Carrito> ObtenerPropioAsync(int usuarioId, CancellationToken ct);
    Task<CarritoDto> AgregarAsync(int usuarioId, AgregarItemDto datos, CancellationToken ct);
    Task<CarritoDto> ActualizarAsync(int usuarioId, int productoId, ActualizarItemDto datos, CancellationToken ct);
    Task EliminarAsync(int usuarioId, int productoId, CancellationToken ct);
}
