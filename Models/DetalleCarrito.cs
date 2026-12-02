namespace DSW_3P_PF_76712.Models;

public class DetalleCarrito
{
    public int Id { get; set; }
    public int CarritoId { get; set; }
    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public int Cantidad { get; set; }
}
