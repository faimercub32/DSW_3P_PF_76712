using DSW_3P_PF_76712.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DSW_3P_PF_76712.Controllers;

public class ManejadorErrores(IProblemDetailsService problemas, ILogger<ManejadorErrores> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (estado, detalle) = exception switch
        {
            ErrorServicio error => (error.Tipo switch
            {
                TipoError.Validacion => 400,
                TipoError.Credenciales => 401,
                TipoError.Prohibido => 403,
                TipoError.NoEncontrado => 404,
                TipoError.Conflicto => 409,
                _ => 500
            }, error.Message),
            DbUpdateConcurrencyException => (409, "El recurso cambió durante la operación. Intenta otra vez."),
            DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } } =>
                (409, "Ya existe un registro con esos datos."),
            SqlException { Number: 1205 } or DbUpdateException { InnerException: SqlException { Number: 1205 } } =>
                (409, "Hubo una actualización simultánea. Intenta otra vez."),
            _ => (500, "Ocurrió un error interno.")
        };

        if (estado == 500)
            logger.LogError(exception, "Error interno en la solicitud {TraceId}.", context.TraceIdentifier);

        context.Response.StatusCode = estado;
        await problemas.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = new ProblemDetails { Status = estado, Detail = detalle, Instance = context.Request.Path }
        });
        return true;
    }
}
