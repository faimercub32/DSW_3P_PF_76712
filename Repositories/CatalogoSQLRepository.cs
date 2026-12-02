using DSW_3P_PF_76712.Data;
using DSW_3P_PF_76712.Models;
using Microsoft.EntityFrameworkCore;

namespace DSW_3P_PF_76712.Repositories;

public class CatalogoSQLRepository(AppDbContext context) : ICatalogoRepository
{
    public Task<List<Categoria>> ObtenerCategoriasActivasAsync(CancellationToken ct) =>
        context.Categorias.AsNoTracking().Where(x => x.Activa).OrderBy(x => x.Nombre)
            .ThenBy(x => x.Id).ToListAsync(ct);

    public Task<Categoria?> ObtenerCategoriaAsync(int id, CancellationToken ct) =>
        context.Categorias.SingleOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<Producto>> BuscarProductosActivosAsync(int? categoriaId, string? busqueda, CancellationToken ct)
    {
        var productos = context.Productos.AsNoTracking().Include(x => x.Categoria)
            .Where(x => x.Activo && x.Categoria.Activa);
        if (categoriaId.HasValue)
            productos = productos.Where(x => x.CategoriaId == categoriaId.Value);
        if (busqueda is not null)
            productos = productos.Where(x => x.Nombre.Contains(busqueda) ||
                (x.Descripcion != null && x.Descripcion.Contains(busqueda)));

        return productos.OrderBy(x => x.Nombre).ThenBy(x => x.Id).ToListAsync(ct);
    }

    public Task<Producto?> ObtenerProductoAsync(int id, CancellationToken ct) =>
        context.Productos.Include(x => x.Categoria).SingleOrDefaultAsync(x => x.Id == id, ct);

    public void AgregarCategoria(Categoria categoria) => context.Categorias.Add(categoria);
    public void AgregarProducto(Producto producto) => context.Productos.Add(producto);
}
