using Fixa.Api.Modelos;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Fixa.Api.Seguridad;

public sealed class ManejadorErrores(IProblemDetailsService problemas, ILogger<ManejadorErrores> log) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception error, CancellationToken cancelacion)
    {
        var conflicto = MensajeConflicto(error);
        var (estado, titulo) = error switch
        {
            ConflictoUnicidadException => (StatusCodes.Status409Conflict, error.Message),
            _ when conflicto is not null => (StatusCodes.Status409Conflict, conflicto),
            ReglaNegocioException => (StatusCodes.Status422UnprocessableEntity, error.Message),
            NoEncontradoException => (StatusCodes.Status404NotFound, error.Message),
            IdentidadTokenInvalidaException => (StatusCodes.Status401Unauthorized, "Identidad del token no válida."),
            AccesoVecinoDenegadoException => (StatusCodes.Status401Unauthorized, AccesoVecinoDenegadoException.Mensaje),
            UnauthorizedAccessException => (StatusCodes.Status403Forbidden, "No tienes permiso para esta acción."),
            _ => (StatusCodes.Status500InternalServerError, "Ocurrió un error inesperado. Intenta de nuevo."),
        };
        if (estado == StatusCodes.Status500InternalServerError)
            log.LogError(error, "Error no controlado en {Ruta}", contexto.Request.Path);

        contexto.Response.StatusCode = estado;
        return await problemas.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = contexto,
            ProblemDetails = new ProblemDetails { Status = estado, Title = titulo },
        });
    }

    private static string? MensajeConflicto(Exception error)
    {
        var postgres = error as PostgresException ?? (error as DbUpdateException)?.InnerException as PostgresException;
        if (postgres?.SqlState != PostgresErrorCodes.UniqueViolation)
            return null;

        return postgres.ConstraintName switch
        {
            "cuadrillas_unidad_id_nombre_unique" => "Ya existe una cuadrilla con ese nombre en la unidad.",
            "plantillas_notificacion_estado_unique" => "Ya existe una plantilla para ese estado.",
            "usuarios_correo_unique" => "Ya existe una cuenta con ese correo.",
            "categorias_codigo_unique" or "categorias_nombre_unique" => "Ya existe una categoría con esos datos.",
            _ => null,
        };
    }
}
