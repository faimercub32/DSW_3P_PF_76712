using Microsoft.IdentityModel.Tokens;

namespace DSW_3P_PF_76712.Services;

public sealed record ConfiguracionJwt(string Issuer, string Audience, SymmetricSecurityKey Clave, int Minutos)
{
    public static ConfiguracionJwt Leer(IConfiguration configuracion)
    {
        var seccion = configuracion.GetRequiredSection("Jwt");
        var clave = Convert.FromBase64String(seccion["Key"] ??
            throw new InvalidOperationException("Configura Jwt:Key con una clave Base64 de al menos 32 bytes."));
        var minutos = seccion.GetValue<int>("Minutos");
        if (clave.Length < 32 || minutos is < 1 or > 1440)
            throw new InvalidOperationException("Configura una clave JWT de al menos 32 bytes y una duración de 1 a 1440 minutos.");

        return new ConfiguracionJwt(
            seccion["Issuer"] ?? throw new InvalidOperationException("Falta configurar Jwt:Issuer."),
            seccion["Audience"] ?? throw new InvalidOperationException("Falta configurar Jwt:Audience."),
            new SymmetricSecurityKey(clave), minutos);
    }
}
