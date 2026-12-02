using DSW_3P_PF_76712.DTOs;
using DSW_3P_PF_76712.Models;

namespace DSW_3P_PF_76712.Services;

public interface IPedidoService
{
    Task<PedidoDto> CheckoutAsync(int usuarioId, CheckoutDto datos, CancellationToken ct);
    Task<IReadOnlyList<PedidoDto>> ListarPropiosAsync(int usuarioId, CancellationToken ct);
    Task<PedidoDto> ObtenerPropioAsync(int usuarioId, int id, CancellationToken ct);
    Task<PedidoDto> CancelarPropioAsync(int usuarioId, int id, CancellationToken ct);
    Task<IReadOnlyList<PedidoDto>> ListarAdministracionAsync(EstadoPedido? estado, CancellationToken ct);
    Task<PedidoDto> ObtenerAdministracionAsync(int id, CancellationToken ct);
    Task<PedidoDto> ActualizarEstadoAsync(int id, EstadoPedido estado, CancellationToken ct);
    Task<ResumenPedidosDto> ResumenAsync(CancellationToken ct);
}
