using DSW_3P_PF_76712.Data;
using DSW_3P_PF_76712.Models;
using Microsoft.EntityFrameworkCore;

namespace DSW_3P_PF_76712.Repositories;

public class DireccionSQLRepository(AppDbContext context) : IDireccionRepository
{
    public Task<List<Direccion>> ObtenerDelUsuarioAsync(int usuarioId, CancellationToken ct) =>
        context.Direcciones.Where(x => x.UsuarioId == usuarioId)
            .OrderByDescending(x => x.Predeterminada).ThenBy(x => x.Id).ToListAsync(ct);

    public Task<Direccion?> ObtenerPorIdAsync(int id, CancellationToken ct) =>
        context.Direcciones.SingleOrDefaultAsync(x => x.Id == id, ct);

    public void Agregar(Direccion direccion) => context.Direcciones.Add(direccion);
    public void Eliminar(Direccion direccion) => context.Direcciones.Remove(direccion);
}
