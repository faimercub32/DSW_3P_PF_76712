namespace DSW_3P_PF_76712.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Correo { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Rol { get; set; } = Roles.Cliente;
    public Carrito? Carrito { get; set; }
}

public static class Roles
{
    public const string Cliente = "Cliente";
    public const string Administrador = "Administrador";
}
