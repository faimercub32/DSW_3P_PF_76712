using System.ComponentModel.DataAnnotations;
using DSW_3P_PF_76712.DTOs;
using DSW_3P_PF_76712.Models;
using DSW_3P_PF_76712.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSW_3P_PF_76712.Controllers;

[ApiController]
[Route("api/productos")]
public class ProductosController(ICatalogoService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductoDto>>> ObtenerTodos(
        [FromQuery] int? categoriaId, [FromQuery, StringLength(150)] string? busqueda, CancellationToken ct) =>
        Ok(await service.BuscarProductosAsync(categoriaId, busqueda, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoDto>> ObtenerPorId(int id, CancellationToken ct) =>
        Ok(await service.ObtenerProductoAsync(id, ct));

    [Authorize(Roles = Roles.Administrador)]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<ProductoDto>> Agregar(GuardarProductoDto datos, CancellationToken ct)
    {
        var recurso = await service.CrearProductoAsync(datos, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = recurso.Id }, recurso);
    }

    [Authorize(Roles = Roles.Administrador)]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(int id, GuardarProductoDto datos, CancellationToken ct)
    {
        await service.ActualizarProductoAsync(id, datos, ct);
        return NoContent();
    }

    [Authorize(Roles = Roles.Administrador)]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Desactivar(int id, CancellationToken ct)
    {
        await service.DesactivarProductoAsync(id, ct);
        return NoContent();
    }
}
