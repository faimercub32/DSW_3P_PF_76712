namespace DSW_3P_PF_76712.Models;

public class Direccion
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string Destinatario { get; set; } = "";
    public string Calle { get; set; } = "";
    public string Colonia { get; set; } = "";
    public string Ciudad { get; set; } = "";
    public string Estado { get; set; } = "";
    public string CodigoPostal { get; set; } = "";
    public bool Predeterminada { get; set; }
}
