using DSW_3P_PF_76712.DTOs;
using DSW_3P_PF_76712.Models;
using DSW_3P_PF_76712.Repositories;

namespace DSW_3P_PF_76712.Services;

public class DireccionService(IDireccionRepository repository, IUnidadDeTrabajo unidad) : IDireccionService
{
    public async Task<IReadOnlyList<DireccionDto>> ListarAsync(int usuarioId, CancellationToken ct) =>
        (await repository.ObtenerDelUsuarioAsync(usuarioId, ct)).Select(Mapear).ToList();

    public async Task<DireccionDto> ObtenerAsync(int usuarioId, int id, CancellationToken ct) =>
        Mapear(await ObtenerPropiaAsync(usuarioId, id, ct));

    public async Task<Direccion> ObtenerPropiaAsync(int usuarioId, int id, CancellationToken ct)
    {
        var direccion = await repository.ObtenerPorIdAsync(id, ct)
            ?? throw new ErrorServicio(TipoError.NoEncontrado, "No existe la dirección.");
        if (direccion.UsuarioId != usuarioId)
            throw new ErrorServicio(TipoError.Prohibido, "La dirección pertenece a otro usuario.");

        return direccion;
    }

    public async Task<DireccionDto> AgregarAsync(int usuarioId, GuardarDireccionDto datos, CancellationToken ct)
    {
        var direccion = await unidad.EnTransaccionAsync(async () =>
        {
            var direcciones = await repository.ObtenerDelUsuarioAsync(usuarioId, ct);
            var nueva = new Direccion { UsuarioId = usuarioId };
            Aplicar(nueva, datos);
            if (datos.Predeterminada || direcciones.Count == 0)
                await MarcarPredeterminadaAsync(nueva, direcciones, ct);

            repository.Agregar(nueva);
            return nueva;
        }, ct);

        return Mapear(direccion);
    }

    public Task ActualizarAsync(int usuarioId, int id, GuardarDireccionDto datos, CancellationToken ct) =>
        unidad.EnTransaccionAsync(async () =>
        {
            var direccion = await ObtenerPropiaAsync(usuarioId, id, ct);
            Aplicar(direccion, datos);
            if (datos.Predeterminada && !direccion.Predeterminada)
                await MarcarPredeterminadaAsync(direccion, await repository.ObtenerDelUsuarioAsync(usuarioId, ct), ct);

            return true;
        }, ct);

    public Task PredeterminarAsync(int usuarioId, int id, CancellationToken ct) =>
        unidad.EnTransaccionAsync(async () =>
        {
            var direccion = await ObtenerPropiaAsync(usuarioId, id, ct);
            await MarcarPredeterminadaAsync(direccion, await repository.ObtenerDelUsuarioAsync(usuarioId, ct), ct);
            return true;
        }, ct);

    public Task EliminarAsync(int usuarioId, int id, CancellationToken ct) =>
        unidad.EnTransaccionAsync(async () =>
        {
            var direccion = await ObtenerPropiaAsync(usuarioId, id, ct);
            repository.Eliminar(direccion);
            if (direccion.Predeterminada)
            {
                var direcciones = await repository.ObtenerDelUsuarioAsync(usuarioId, ct);
                var reemplazo = direcciones.FirstOrDefault(x => x.Id != id);
                if (reemplazo is not null)
                {
                    await unidad.GuardarAsync(ct);
                    reemplazo.Predeterminada = true;
                }
            }

            return true;
        }, ct);

    private async Task MarcarPredeterminadaAsync(Direccion direccion, List<Direccion> direcciones, CancellationToken ct)
    {
        if (direccion.Predeterminada)
            return;

        var anterior = direcciones.FirstOrDefault(x => x.Predeterminada);
        if (anterior is not null)
        {
            // Libera el índice único antes de marcar la siguiente, dentro de la misma transacción.
            anterior.Predeterminada = false;
            await unidad.GuardarAsync(ct);
        }

        direccion.Predeterminada = true;
    }

    private static void Aplicar(Direccion x, GuardarDireccionDto datos)
    {
        x.Destinatario = datos.Destinatario.Trim();
        x.Calle = datos.Calle.Trim();
        x.Colonia = datos.Colonia.Trim();
        x.Ciudad = datos.Ciudad.Trim();
        x.Estado = datos.Estado.Trim();
        x.CodigoPostal = datos.CodigoPostal.Trim();
    }

    private static DireccionDto Mapear(Direccion x) => new(x.Id, x.Destinatario, x.Calle, x.Colonia,
        x.Ciudad, x.Estado, x.CodigoPostal, x.Predeterminada);
}
