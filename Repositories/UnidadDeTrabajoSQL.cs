using System.Data;
using DSW_3P_PF_76712.Data;
using Microsoft.EntityFrameworkCore;

namespace DSW_3P_PF_76712.Repositories;

public class UnidadDeTrabajoSQL(AppDbContext context) : IUnidadDeTrabajo
{
    public Task GuardarAsync(CancellationToken ct) => context.SaveChangesAsync(ct);

    public async Task<T> EnTransaccionAsync<T>(Func<Task<T>> operacion, CancellationToken ct)
    {
        // Las lecturas de stock y carrito se mantienen consistentes hasta confirmar.
        await using var transaccion = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var resultado = await operacion();
        await context.SaveChangesAsync(ct);
        await transaccion.CommitAsync(ct);
        return resultado;
    }
}
