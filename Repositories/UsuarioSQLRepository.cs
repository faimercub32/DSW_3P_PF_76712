using DSW_3P_PF_76712.Data;
using DSW_3P_PF_76712.Models;
using Microsoft.EntityFrameworkCore;

namespace DSW_3P_PF_76712.Repositories;

public class UsuarioSQLRepository(AppDbContext context) : IUsuarioRepository
{
    public Task<Usuario?> ObtenerPorCorreoAsync(string correo, CancellationToken ct) =>
        context.Usuarios.SingleOrDefaultAsync(x => x.Correo == correo, ct);

    public Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken ct) =>
        context.Usuarios.SingleOrDefaultAsync(x => x.Id == id, ct);

    public void Agregar(Usuario usuario) => context.Usuarios.Add(usuario);
}
