using System.ComponentModel.DataAnnotations;

namespace DSW_3P_PF_76712.DTOs;

public record RegistroDto(
    [Required, StringLength(100)] string Nombre,
    [Required, EmailAddress, StringLength(254)] string Correo,
    [Required, StringLength(128, MinimumLength = 8)] string Password);

public record LoginDto(
    [Required, EmailAddress, StringLength(254)] string Correo,
    [Required, StringLength(128)] string Password);

public record UsuarioDto(int Id, string Nombre, string Correo, string Rol);
public record TokenDto(string Token, DateTimeOffset ExpiraEn, UsuarioDto Usuario);
