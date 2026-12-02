using DSW_3P_PF_76712.Models;

namespace DSW_3P_PF_76712.Services;

internal static class ReglasCarrito
{
    public static bool HayStock(Producto producto, long cantidad) =>
        producto.Activo && producto.Categoria.Activa && cantidad > 0 && cantidad <= producto.Stock;

    public static void ValidarDisponibilidad(Producto producto, long cantidad)
    {
        if (!producto.Activo || !producto.Categoria.Activa)
            throw new ErrorServicio(TipoError.Conflicto, $"El producto {producto.Nombre} está inactivo.");
        if (!HayStock(producto, cantidad))
            throw new ErrorServicio(TipoError.Conflicto, $"Stock insuficiente para {producto.Nombre}.");
    }

    public static (decimal Subtotal, decimal Envio, decimal Total) CalcularImportes(decimal subtotal)
    {
        var envio = subtotal > 0m && subtotal < 999m ? 99m : 0m;
        return (subtotal, envio, subtotal + envio);
    }
}
