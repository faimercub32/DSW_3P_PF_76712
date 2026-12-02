using DSW_3P_PF_76712.DTOs;
using DSW_3P_PF_76712.Models;
using DSW_3P_PF_76712.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSW_3P_PF_76712.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriasController(ICatalogoService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoriaDto>>> ObtenerTodos(CancellationToken ct) =>
        Ok(await service.ObtenerCategoriasAsync(ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaDto>> ObtenerPorId(int id, CancellationToken ct) =>
        Ok(await service.ObtenerCategoriaAsync(id, ct));

    [Authorize(Roles = Roles.Administrador)]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<CategoriaDto>> Agregar(GuardarCategoriaDto datos, CancellationToken ct)
    {
        var recurso = await service.CrearCategoriaAsync(datos, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = recurso.Id }, recurso);
    }

    [Authorize(Roles = Roles.Administrador)]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(int id, GuardarCategoriaDto datos, CancellationToken ct)
    {
        await service.ActualizarCategoriaAsync(id, datos, ct);
        return NoContent();
    }

    [Authorize(Roles = Roles.Administrador)]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Desactivar(int id, CancellationToken ct)
    {
        await service.DesactivarCategoriaAsync(id, ct);
        return NoContent();
    }
}
