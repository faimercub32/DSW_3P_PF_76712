using System.ComponentModel.DataAnnotations;

namespace DSW_3P_PF_76712.DTOs;

public record GuardarCategoriaDto(
    [Required, StringLength(100)] string Nombre,
    [StringLength(500)] string? Descripcion);

public record CategoriaDto(int Id, string Nombre, string? Descripcion, bool Activa);

public record GuardarProductoDto(
    [Range(1, int.MaxValue)] int CategoriaId,
    [Required, StringLength(150)] string Nombre,
    [StringLength(1000)] string? Descripcion,
    [StringLength(500), Url] string? ImagenUrl,
    [Range(typeof(decimal), "0.01", "9999999.99", ParseLimitsInInvariantCulture = true)] decimal Precio,
    [Range(0, int.MaxValue)] int Stock);

public record ProductoDto(int Id, int CategoriaId, string Categoria, string Nombre,
    string? Descripcion, string? ImagenUrl, decimal Precio, int Stock, bool Activo);
