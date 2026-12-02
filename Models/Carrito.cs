namespace DSW_3P_PF_76712.Models;

public class Carrito
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public List<DetalleCarrito> Items { get; set; } = [];
}
