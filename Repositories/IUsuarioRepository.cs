using DSW_3P_PF_76712.Models;

namespace DSW_3P_PF_76712.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> ObtenerPorCorreoAsync(string correo, CancellationToken ct);
    Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken ct);
    void Agregar(Usuario usuario);
}
