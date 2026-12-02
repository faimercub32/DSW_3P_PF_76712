using DSW_3P_PF_76712.DTOs;
using DSW_3P_PF_76712.Models;
using DSW_3P_PF_76712.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSW_3P_PF_76712.Controllers;

[ApiController]
[Authorize(Roles = Roles.Administrador)]
[Route("api/admin/pedidos")]
public class AdminPedidosController(IPedidoService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PedidoDto>>> Listar(
        [FromQuery] EstadoPedido? estado, CancellationToken ct) =>
        Ok(await service.ListarAdministracionAsync(estado, ct));

    [HttpGet("resumen")]
    public async Task<ActionResult<ResumenPedidosDto>> Resumen(CancellationToken ct) =>
        Ok(await service.ResumenAsync(ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoDto>> ObtenerPorId(int id, CancellationToken ct) =>
        Ok(await service.ObtenerAdministracionAsync(id, ct));

    [HttpPatch("{id:int}/estado")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PedidoDto>> ActualizarEstado(int id, ActualizarEstadoDto datos, CancellationToken ct) =>
        Ok(await service.ActualizarEstadoAsync(id, datos.Estado, ct));
}
