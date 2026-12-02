namespace DSW_3P_PF_76712.Models;

public class Pedido
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string Folio { get; set; } = "";
    public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;
    public DateTimeOffset Fecha { get; set; }
    public string DireccionEnvio { get; set; } = "";
    public decimal Subtotal { get; set; }
    public decimal Envio { get; set; }
    public decimal Total { get; set; }
    public List<DetallePedido> Detalles { get; set; } = [];
}

public enum EstadoPedido
{
    Pendiente = 1,
    Pagado,
    Enviado,
    Entregado,
    Cancelado
}
