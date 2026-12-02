using DSW_3P_PF_76712.DTOs;
using DSW_3P_PF_76712.Models;
using DSW_3P_PF_76712.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSW_3P_PF_76712.Controllers;

[ApiController]
[Authorize(Roles = Roles.Cliente)]
[Route("api/direcciones")]
public class DireccionesController(IDireccionService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DireccionDto>>> Listar(CancellationToken ct) =>
        Ok(await service.ListarAsync(UsuarioId, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DireccionDto>> ObtenerPorId(int id, CancellationToken ct) =>
        Ok(await service.ObtenerAsync(UsuarioId, id, ct));

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<DireccionDto>> Agregar(GuardarDireccionDto datos, CancellationToken ct)
    {
        var direccion = await service.AgregarAsync(UsuarioId, datos, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = direccion.Id }, direccion);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(int id, GuardarDireccionDto datos, CancellationToken ct)
    {
        await service.ActualizarAsync(UsuarioId, id, datos, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/predeterminada")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Predeterminar(int id, CancellationToken ct)
    {
        await service.PredeterminarAsync(UsuarioId, id, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        await service.EliminarAsync(UsuarioId, id, ct);
        return NoContent();
    }
}
