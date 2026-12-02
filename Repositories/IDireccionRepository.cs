using DSW_3P_PF_76712.Models;

namespace DSW_3P_PF_76712.Repositories;

public interface IDireccionRepository
{
    Task<List<Direccion>> ObtenerDelUsuarioAsync(int usuarioId, CancellationToken ct);
    Task<Direccion?> ObtenerPorIdAsync(int id, CancellationToken ct);
    void Agregar(Direccion direccion);
    void Eliminar(Direccion direccion);
}
