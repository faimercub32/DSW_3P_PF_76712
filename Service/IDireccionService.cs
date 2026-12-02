using DSW_3P_PF_76712.DTOs;
using DSW_3P_PF_76712.Models;

namespace DSW_3P_PF_76712.Services;

public interface IDireccionService
{
    Task<IReadOnlyList<DireccionDto>> ListarAsync(int usuarioId, CancellationToken ct);
    Task<DireccionDto> ObtenerAsync(int usuarioId, int id, CancellationToken ct);
    Task<Direccion> ObtenerPropiaAsync(int usuarioId, int id, CancellationToken ct);
    Task<DireccionDto> AgregarAsync(int usuarioId, GuardarDireccionDto datos, CancellationToken ct);
    Task ActualizarAsync(int usuarioId, int id, GuardarDireccionDto datos, CancellationToken ct);
    Task PredeterminarAsync(int usuarioId, int id, CancellationToken ct);
    Task EliminarAsync(int usuarioId, int id, CancellationToken ct);
}
