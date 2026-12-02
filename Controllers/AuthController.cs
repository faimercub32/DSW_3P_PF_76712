using DSW_3P_PF_76712.DTOs;
using DSW_3P_PF_76712.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DSW_3P_PF_76712.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService service) : ApiControllerBase
{
    [HttpPost("registro")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioDto>> Registrar(RegistroDto datos, CancellationToken ct)
    {
        var usuario = await service.RegistrarAsync(datos, ct);
        return CreatedAtAction(nameof(Perfil), usuario);
    }

    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenDto>> Login(LoginDto datos, CancellationToken ct) =>
        Ok(await service.LoginAsync(datos, ct));

    [Authorize]
    [HttpGet("perfil")]
    public async Task<ActionResult<UsuarioDto>> Perfil(CancellationToken ct) =>
        Ok(await service.PerfilAsync(UsuarioId, ct));
}
