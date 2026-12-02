using DSW_3P_PF_76712.Models;

namespace DSW_3P_PF_76712.Repositories;

public interface ICatalogoRepository
{
    Task<List<Categoria>> ObtenerCategoriasActivasAsync(CancellationToken ct);
    Task<Categoria?> ObtenerCategoriaAsync(int id, CancellationToken ct);
    Task<List<Producto>> BuscarProductosActivosAsync(int? categoriaId, string? busqueda, CancellationToken ct);
    Task<Producto?> ObtenerProductoAsync(int id, CancellationToken ct);
    void AgregarCategoria(Categoria categoria);
    void AgregarProducto(Producto producto);
}
