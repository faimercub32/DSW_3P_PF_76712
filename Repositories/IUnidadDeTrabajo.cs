namespace DSW_3P_PF_76712.Repositories;

public interface IUnidadDeTrabajo
{
    Task GuardarAsync(CancellationToken ct);
    Task<T> EnTransaccionAsync<T>(Func<Task<T>> operacion, CancellationToken ct);
}
