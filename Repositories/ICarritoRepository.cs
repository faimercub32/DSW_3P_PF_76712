using DSW_3P_PF_76712.Models;

namespace DSW_3P_PF_76712.Repositories;

public interface ICarritoRepository
{
    Task<Carrito?> ObtenerDelUsuarioAsync(int usuarioId, CancellationToken ct);
    void EliminarItem(DetalleCarrito item);
    void EliminarItems(IEnumerable<DetalleCarrito> items);
}
