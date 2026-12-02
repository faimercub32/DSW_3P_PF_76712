using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using DSW_3P_PF_76712.DTOs;
using DSW_3P_PF_76712.Models;
using DSW_3P_PF_76712.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace DSW_3P_PF_76712.Services;

public class AuthService(IUsuarioRepository repository, IUnidadDeTrabajo unidad,
    IPasswordHasher<Usuario> hasher, ConfiguracionJwt jwt) : IAuthService
{
    public async Task<UsuarioDto> RegistrarAsync(RegistroDto datos, CancellationToken ct)
    {
        var correo = NormalizarCorreo(datos.Correo);
        if (await repository.ObtenerPorCorreoAsync(correo, ct) is not null)
            throw new ErrorServicio(TipoError.Conflicto, "El correo ya está registrado.");

        var usuario = AgregarUsuario(datos, correo, Roles.Cliente);
        await unidad.GuardarAsync(ct);
        return Mapear(usuario);
    }

    public async Task<TokenDto> LoginAsync(LoginDto datos, CancellationToken ct)
    {
        var usuario = await repository.ObtenerPorCorreoAsync(NormalizarCorreo(datos.Correo), ct);
        var verificacion = usuario is null
            ? PasswordVerificationResult.Failed
            : hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, datos.Password);
        if (usuario is null || verificacion == PasswordVerificationResult.Failed)
            throw new ErrorServicio(TipoError.Credenciales, "Correo o contraseña incorrectos.");

        if (verificacion == PasswordVerificationResult.SuccessRehashNeeded)
        {
            usuario.PasswordHash = hasher.HashPassword(usuario, datos.Password);
            await unidad.GuardarAsync(ct);
        }

        var ahora = DateTimeOffset.UtcNow;
        var expiraEn = ahora.AddMinutes(jwt.Minutos);
        var token = new JwtSecurityToken(jwt.Issuer, jwt.Audience,
            [
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString(CultureInfo.InvariantCulture)),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Correo),
                new Claim("role", usuario.Rol)
            ],
            ahora.UtcDateTime, expiraEn.UtcDateTime,
            new SigningCredentials(jwt.Clave, SecurityAlgorithms.HmacSha256));

        return new TokenDto(new JwtSecurityTokenHandler().WriteToken(token), expiraEn, Mapear(usuario));
    }

    public async Task<UsuarioDto> PerfilAsync(int usuarioId, CancellationToken ct)
    {
        var usuario = await repository.ObtenerPorIdAsync(usuarioId, ct)
            ?? throw new ErrorServicio(TipoError.NoEncontrado, "No existe el usuario.");
        return Mapear(usuario);
    }

    public Task CrearAdministradorInicialAsync(RegistroDto datos, CancellationToken ct) =>
        unidad.EnTransaccionAsync(async () =>
        {
            var correo = NormalizarCorreo(datos.Correo);
            var existente = await repository.ObtenerPorCorreoAsync(correo, ct);
            if (existente is null)
                AgregarUsuario(datos, correo, Roles.Administrador);
            else if (existente.Rol != Roles.Administrador)
                throw new InvalidOperationException("El correo del administrador inicial ya pertenece a un cliente.");

            return true;
        }, ct);

    private Usuario AgregarUsuario(RegistroDto datos, string correo, string rol)
    {
        var usuario = new Usuario { Nombre = datos.Nombre.Trim(), Correo = correo, Rol = rol };
        if (rol == Roles.Cliente)
            usuario.Carrito = new Carrito();

        usuario.PasswordHash = hasher.HashPassword(usuario, datos.Password);
        repository.Agregar(usuario);
        return usuario;
    }

    private static string NormalizarCorreo(string correo) => correo.Trim().ToLowerInvariant();

    private static UsuarioDto Mapear(Usuario usuario) =>
        new(usuario.Id, usuario.Nombre, usuario.Correo, usuario.Rol);
}
