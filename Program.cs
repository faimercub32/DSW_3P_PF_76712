using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Text.Json.Serialization;
using DSW_3P_PF_76712.Controllers;
using DSW_3P_PF_76712.Data;
using DSW_3P_PF_76712.DTOs;
using DSW_3P_PF_76712.Models;
using DSW_3P_PF_76712.Repositories;
using DSW_3P_PF_76712.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorErrores>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServerConnection")));

builder.Services.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajoSQL>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioSQLRepository>();
builder.Services.AddScoped<ICatalogoRepository, CatalogoSQLRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICatalogoService, CatalogoService>();
builder.Services.AddScoped<IDireccionRepository, DireccionSQLRepository>();
builder.Services.AddScoped<ICarritoRepository, CarritoSQLRepository>();
builder.Services.AddScoped<IDireccionService, DireccionService>();
builder.Services.AddScoped<ICarritoService, CarritoService>();
builder.Services.AddScoped<IPedidoRepository, PedidoSQLRepository>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

var jwt = ConfiguracionJwt.Leer(builder.Configuration);
builder.Services.AddSingleton(jwt);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = jwt.Issuer,
        ValidAudience = jwt.Audience,
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = jwt.Clave,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        NameClaimType = JwtRegisteredClaimNames.Sub,
        RoleClaimType = "role"
    };
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = context =>
        {
            var sub = context.Principal?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            if (!int.TryParse(sub, NumberStyles.None, CultureInfo.InvariantCulture, out var id) || id <= 0)
                context.Fail("El token requiere un identificador de usuario válido.");

            return Task.CompletedTask;
        }
    };
});
builder.Services.AddAuthorization();

var origenes = builder.Configuration.GetSection("Cors:Origenes").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddPolicy("ClienteWeb", policy =>
    policy.WithOrigins(origenes).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Info.Title = "API REST de comercio electrónico";
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        };
        return Task.CompletedTask;
    });

    options.AddOperationTransformer((operation, context, _) =>
    {
        var metadata = context.Description.ActionDescriptor.EndpointMetadata;
        if (metadata.OfType<IAuthorizeData>().Any() && !metadata.OfType<IAllowAnonymous>().Any())
        {
            operation.Security ??= [];
            operation.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []
            });
            operation.Responses ??= new OpenApiResponses();
            operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Requiere un token válido." });
            operation.Responses.TryAdd("403", new OpenApiResponse { Description = "Acceso denegado." });
        }

        return Task.CompletedTask;
    });
});

var app = builder.Build();

var admin = app.Configuration.GetSection("Administrador");
if (admin.Exists())
{
    var datos = new RegistroDto(admin["Nombre"] ?? "Administrador",
        admin["Correo"] ?? "", admin["Password"] ?? "");
    if (string.IsNullOrWhiteSpace(datos.Nombre) || datos.Nombre.Length > 100
        || datos.Correo.Length > 254 || !new EmailAddressAttribute().IsValid(datos.Correo)
        || string.IsNullOrWhiteSpace(datos.Password)
        || datos.Password.Length is < RegistroDto.LongitudMinimaPassword or > RegistroDto.LongitudMaximaPassword)
        throw new InvalidOperationException(
            "Configura un administrador inicial con nombre, correo y una contraseña de " +
            $"{RegistroDto.LongitudMinimaPassword} a {RegistroDto.LongitudMaximaPassword} caracteres.");

    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<IAuthService>()
        .CrearAdministradorInicialAsync(datos, app.Lifetime.ApplicationStopping);
}

app.UseExceptionHandler();
app.UseStatusCodePages();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "E-commerce API v1"));
}
else
{
    app.UseHttpsRedirection();
}

app.UseCors("ClienteWeb");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
