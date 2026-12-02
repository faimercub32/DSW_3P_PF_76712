using DSW_3P_PF_76712.DTOs;
using DSW_3P_PF_76712.Models;
using DSW_3P_PF_76712.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSW_3P_PF_76712.Controllers;

[ApiController]
[Authorize(Roles = Roles.Cliente)]
[Route("api/pedidos")]
public class PedidosController(IPedidoService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PedidoDto>>> Listar(CancellationToken ct) =>
        Ok(await service.ListarPropiosAsync(UsuarioId, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoDto>> ObtenerPorId(int id, CancellationToken ct) =>
        Ok(await service.ObtenerPropioAsync(UsuarioId, id, ct));

    [HttpPost("checkout")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PedidoDto>> Checkout(CheckoutDto datos, CancellationToken ct)
    {
        var pedido = await service.CheckoutAsync(UsuarioId, datos, ct);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = pedido.Id }, pedido);
    }

    [HttpPatch("{id:int}/cancelar")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PedidoDto>> Cancelar(int id, CancellationToken ct) =>
        Ok(await service.CancelarPropioAsync(UsuarioId, id, ct));
}
