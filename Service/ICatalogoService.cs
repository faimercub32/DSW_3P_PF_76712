using DSW_3P_PF_76712.DTOs;

namespace DSW_3P_PF_76712.Services;

public interface ICatalogoService
{
    Task<IReadOnlyList<CategoriaDto>> ObtenerCategoriasAsync(CancellationToken ct);
    Task<CategoriaDto> ObtenerCategoriaAsync(int id, CancellationToken ct);
    Task<CategoriaDto> CrearCategoriaAsync(GuardarCategoriaDto datos, CancellationToken ct);
    Task ActualizarCategoriaAsync(int id, GuardarCategoriaDto datos, CancellationToken ct);
    Task DesactivarCategoriaAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<ProductoDto>> BuscarProductosAsync(int? categoriaId, string? busqueda, CancellationToken ct);
    Task<ProductoDto> ObtenerProductoAsync(int id, CancellationToken ct);
    Task<ProductoDto> CrearProductoAsync(GuardarProductoDto datos, CancellationToken ct);
    Task ActualizarProductoAsync(int id, GuardarProductoDto datos, CancellationToken ct);
    Task DesactivarProductoAsync(int id, CancellationToken ct);
}
