using DSW_3P_PF_76712.DTOs;

namespace DSW_3P_PF_76712.Services;

public interface IAuthService
{
    Task<UsuarioDto> RegistrarAsync(RegistroDto datos, CancellationToken ct);
    Task<TokenDto> LoginAsync(LoginDto datos, CancellationToken ct);
    Task<UsuarioDto> PerfilAsync(int usuarioId, CancellationToken ct);
    Task CrearAdministradorInicialAsync(RegistroDto datos, CancellationToken ct);
}
