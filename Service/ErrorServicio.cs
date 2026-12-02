namespace DSW_3P_PF_76712.Services;

public enum TipoError { Validacion, Credenciales, Prohibido, NoEncontrado, Conflicto }

public sealed class ErrorServicio(TipoError tipo, string mensaje) : Exception(mensaje)
{
    public TipoError Tipo { get; } = tipo;
}
