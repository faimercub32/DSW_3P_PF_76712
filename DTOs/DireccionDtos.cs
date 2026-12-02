using System.ComponentModel.DataAnnotations;

namespace DSW_3P_PF_76712.DTOs;

public record GuardarDireccionDto(
    [Required, StringLength(100)] string Destinatario,
    [Required, StringLength(180)] string Calle,
    [Required, StringLength(100)] string Colonia,
    [Required, StringLength(100)] string Ciudad,
    [Required, StringLength(100)] string Estado,
    [Required, StringLength(12)] string CodigoPostal,
    bool Predeterminada = false);

public record DireccionDto(int Id, string Destinatario, string Calle, string Colonia,
    string Ciudad, string Estado, string CodigoPostal, bool Predeterminada);
