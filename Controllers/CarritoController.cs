using DSW_3P_PF_76712.DTOs;
using DSW_3P_PF_76712.Models;
using DSW_3P_PF_76712.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSW_3P_PF_76712.Controllers;

[ApiController]
[Authorize(Roles = Roles.Cliente)]
[Route("api/carrito")]
public class CarritoController(ICarritoService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<CarritoDto>> Obtener(CancellationToken ct) =>
        Ok(await service.ObtenerAsync(UsuarioId, ct));

    [HttpPost("items")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CarritoDto>> Agregar(AgregarItemDto datos, CancellationToken ct) =>
        Ok(await service.AgregarAsync(UsuarioId, datos, ct));

    [HttpPut("items/{productoId:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CarritoDto>> Actualizar(int productoId, ActualizarItemDto datos, CancellationToken ct) =>
        Ok(await service.ActualizarAsync(UsuarioId, productoId, datos, ct));

    [HttpDelete("items/{productoId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int productoId, CancellationToken ct)
    {
        await service.EliminarAsync(UsuarioId, productoId, ct);
        return NoContent();
    }
}
