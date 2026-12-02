using DSW_3P_PF_76712.Models;

namespace DSW_3P_PF_76712.Repositories;

public interface IPedidoRepository
{
    Task<List<Pedido>> ListarAsync(int? usuarioId, EstadoPedido? estado, CancellationToken ct);
    Task<Pedido?> ObtenerPorIdAsync(int id, CancellationToken ct);
    Task<List<(EstadoPedido Estado, int Cantidad, decimal Importe)>> ContarPorEstadoAsync(CancellationToken ct);
    void Agregar(Pedido pedido);
}
