using DSW_3P_PF_76712.Data;
using DSW_3P_PF_76712.Models;
using Microsoft.EntityFrameworkCore;

namespace DSW_3P_PF_76712.Repositories;

public class CarritoSQLRepository(AppDbContext context) : ICarritoRepository
{
    public Task<Carrito?> ObtenerDelUsuarioAsync(int usuarioId, CancellationToken ct) =>
        context.Carritos.Include(x => x.Items).ThenInclude(x => x.Producto).ThenInclude(x => x.Categoria)
            .SingleOrDefaultAsync(x => x.UsuarioId == usuarioId, ct);

    public void EliminarItem(DetalleCarrito item) => context.DetallesCarrito.Remove(item);

    public void EliminarItems(IEnumerable<DetalleCarrito> items) => context.DetallesCarrito.RemoveRange(items);
}
