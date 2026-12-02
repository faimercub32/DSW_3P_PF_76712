using DSW_3P_PF_76712.DTOs;
using DSW_3P_PF_76712.Models;
using DSW_3P_PF_76712.Repositories;

namespace DSW_3P_PF_76712.Services;

public class CatalogoService(ICatalogoRepository repository, IUnidadDeTrabajo unidad) : ICatalogoService
{
    public async Task<IReadOnlyList<CategoriaDto>> ObtenerCategoriasAsync(CancellationToken ct) =>
        (await repository.ObtenerCategoriasActivasAsync(ct)).Select(MapearCategoria).ToList();

    public async Task<CategoriaDto> ObtenerCategoriaAsync(int id, CancellationToken ct) =>
        MapearCategoria(await CategoriaActivaAsync(id, ct));

    public async Task<CategoriaDto> CrearCategoriaAsync(GuardarCategoriaDto datos, CancellationToken ct)
    {
        var categoria = new Categoria { Nombre = datos.Nombre.Trim(), Descripcion = datos.Descripcion?.Trim() };
        repository.AgregarCategoria(categoria);
        await unidad.GuardarAsync(ct);
        return MapearCategoria(categoria);
    }

    public Task ActualizarCategoriaAsync(int id, GuardarCategoriaDto datos, CancellationToken ct) =>
        unidad.EnTransaccionAsync(async () =>
        {
            var categoria = await CategoriaActivaAsync(id, ct);
            categoria.Nombre = datos.Nombre.Trim();
            categoria.Descripcion = datos.Descripcion?.Trim();
            return true;
        }, ct);

    public Task DesactivarCategoriaAsync(int id, CancellationToken ct) =>
        unidad.EnTransaccionAsync(async () =>
        {
            var categoria = await repository.ObtenerCategoriaAsync(id, ct)
                ?? throw new ErrorServicio(TipoError.NoEncontrado, "No existe la categoría.");
            categoria.Activa = false;
            return true;
        }, ct);

    public async Task<IReadOnlyList<ProductoDto>> BuscarProductosAsync(int? categoriaId, string? busqueda, CancellationToken ct)
    {
        if (categoriaId is <= 0)
            throw new ErrorServicio(TipoError.Validacion, "La categoría debe ser un identificador positivo.");

        var texto = string.IsNullOrWhiteSpace(busqueda) ? null : busqueda.Trim();
        var productos = await repository.BuscarProductosActivosAsync(categoriaId, texto, ct);
        return productos.Select(MapearProducto).ToList();
    }

    public async Task<ProductoDto> ObtenerProductoAsync(int id, CancellationToken ct)
    {
        var producto = await ProductoActivoAsync(id, ct);
        if (!producto.Categoria.Activa)
            throw new ErrorServicio(TipoError.NoEncontrado, "No existe un producto activo con ese identificador.");

        return MapearProducto(producto);
    }

    public async Task<ProductoDto> CrearProductoAsync(GuardarProductoDto datos, CancellationToken ct)
    {
        var producto = await unidad.EnTransaccionAsync(async () =>
        {
            var nuevo = new Producto();
            AplicarProducto(nuevo, datos, await CategoriaActivaAsync(datos.CategoriaId, ct));
            repository.AgregarProducto(nuevo);
            return nuevo;
        }, ct);

        return MapearProducto(producto);
    }

    public Task ActualizarProductoAsync(int id, GuardarProductoDto datos, CancellationToken ct) =>
        unidad.EnTransaccionAsync(async () =>
        {
            var producto = await ProductoActivoAsync(id, ct);
            AplicarProducto(producto, datos, await CategoriaActivaAsync(datos.CategoriaId, ct));
            return true;
        }, ct);

    public Task DesactivarProductoAsync(int id, CancellationToken ct) =>
        unidad.EnTransaccionAsync(async () =>
        {
            var producto = await repository.ObtenerProductoAsync(id, ct)
                ?? throw new ErrorServicio(TipoError.NoEncontrado, "No existe el producto.");
            producto.Activo = false;
            return true;
        }, ct);

    private async Task<Categoria> CategoriaActivaAsync(int id, CancellationToken ct)
    {
        var categoria = await repository.ObtenerCategoriaAsync(id, ct);
        if (categoria is null || !categoria.Activa)
            throw new ErrorServicio(TipoError.NoEncontrado, "No existe una categoría activa con ese identificador.");

        return categoria;
    }

    private async Task<Producto> ProductoActivoAsync(int id, CancellationToken ct)
    {
        var producto = await repository.ObtenerProductoAsync(id, ct);
        if (producto is null || !producto.Activo)
            throw new ErrorServicio(TipoError.NoEncontrado, "No existe un producto activo con ese identificador.");

        return producto;
    }

    private static void AplicarProducto(Producto producto, GuardarProductoDto datos, Categoria categoria)
    {
        if (decimal.Round(datos.Precio, 2) != datos.Precio)
            throw new ErrorServicio(TipoError.Validacion, "El precio admite hasta dos decimales.");

        producto.Nombre = datos.Nombre.Trim();
        producto.Descripcion = datos.Descripcion?.Trim();
        producto.ImagenUrl = datos.ImagenUrl?.Trim();
        producto.Precio = datos.Precio;
        producto.Stock = datos.Stock;
        producto.Categoria = categoria;
        producto.CategoriaId = categoria.Id;
    }

    private static CategoriaDto MapearCategoria(Categoria x) => new(x.Id, x.Nombre, x.Descripcion, x.Activa);

    private static ProductoDto MapearProducto(Producto x) => new(x.Id, x.CategoriaId, x.Categoria.Nombre,
        x.Nombre, x.Descripcion, x.ImagenUrl, x.Precio, x.Stock, x.Activo);
}
