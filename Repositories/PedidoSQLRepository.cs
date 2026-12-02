using DSW_3P_PF_76712.Data;
using DSW_3P_PF_76712.Models;
using Microsoft.EntityFrameworkCore;

namespace DSW_3P_PF_76712.Repositories;

public class PedidoSQLRepository(AppDbContext context) : IPedidoRepository
{
    public Task<List<Pedido>> ListarAsync(int? usuarioId, EstadoPedido? estado, CancellationToken ct)
    {
        var pedidos = context.Pedidos.AsNoTracking().Include(x => x.Detalles).AsQueryable();

        if (usuarioId.HasValue)
            pedidos = pedidos.Where(x => x.UsuarioId == usuarioId.Value);
        if (estado.HasValue)
            pedidos = pedidos.Where(x => x.Estado == estado.Value);

        return pedidos.OrderByDescending(x => x.Fecha).ThenByDescending(x => x.Id).ToListAsync(ct);
    }

    public Task<Pedido?> ObtenerPorIdAsync(int id, CancellationToken ct) =>
        context.Pedidos.Include(x => x.Detalles).ThenInclude(x => x.Producto)
            .SingleOrDefaultAsync(x => x.Id == id, ct);

    public async Task<List<(EstadoPedido Estado, int Cantidad, decimal Importe)>> ContarPorEstadoAsync(CancellationToken ct)
    {
        var filas = await context.Pedidos.GroupBy(x => x.Estado).Select(grupo => new
        {
            Estado = grupo.Key,
            Cantidad = grupo.Count(),
            Importe = grupo.Sum(x => x.Total)
        }).ToListAsync(ct);

        return filas.Select(x => (x.Estado, x.Cantidad, x.Importe)).ToList();
    }

    public void Agregar(Pedido pedido) => context.Pedidos.Add(pedido);
}
