using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;

namespace DSW_3P_PF_76712.Controllers;

public abstract class ApiControllerBase : ControllerBase
{
    protected int UsuarioId => int.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value, CultureInfo.InvariantCulture);
}
