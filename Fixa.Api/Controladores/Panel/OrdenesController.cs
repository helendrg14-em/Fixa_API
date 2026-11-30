using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Seguridad;
using Fixa.Api.Servicios.Auth;
using Fixa.Api.Servicios.Casos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Fixa.Api.Controladores.Panel;

[ApiController]
[Authorize(Roles = Roles.Tecnico)]
[Route("api/v1/panel/ordenes")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
public class OrdenesController(FixaDbContext db, GestorCasos gestor) : ControllerBase
{
    private static readonly string[] estadosAbiertos = [EstadoCaso.Programada.ABd(), EstadoCaso.EnAtencion.ABd()];

    private long TecnicoId => ServicioAutenticacion.Instancia.IdUsuario(User);

    [HttpGet]
    [EndpointSummary("Listar las órdenes de la cuadrilla")]
    [ProducesResponseType<List<OrdenTrabajo>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<OrdenTrabajo>>> Pendientes(CancellationToken cancelacion)
    {
        var cuadrilla = await db.Usuarios.Where(u => u.Id == TecnicoId).Select(u => u.CuadrillaId).FirstOrDefaultAsync(cancelacion);
        var ordenes = await db.Programaciones.AsNoTracking()
            .Where(p => p.Vigente && cuadrilla != null && p.CuadrillaId == cuadrilla && estadosAbiertos.Contains(p.Caso.Estado))
            .OrderBy(p => p.FechaPrevista).ThenBy(p => p.CasoId)
            .Select(p => new OrdenTrabajo(
                p.CasoId,
                p.FechaPrevista,
                p.Caso.Estado,
                p.Caso.Prioridad,
                p.Caso.Categoria.Nombre,
                p.Caso.RequiereVerificacionCampo,
                p.Caso.Reportes.Select(r => new ReporteDeOrden(
                    r.TipoIncidencia, r.Descripcion, r.Direccion, r.Referencia, r.NumeroLuminarias,
                    r.Ubicacion.Y, r.Ubicacion.X,
                    r.FotosReporte.Select(f => f.Url).ToList())).ToList()))
            .ToListAsync(cancelacion);
        return ordenes;
    }

    [HttpPost("{casoId:long}/inicio")]
    [EndpointSummary("Iniciar la atención de un caso")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Iniciar(long casoId, CancellationToken cancelacion)
    {
        await gestor.IniciarAtencionAsync(casoId, TecnicoId, cancelacion);
        return NoContent();
    }

    [HttpPost("{casoId:long}/intervenciones")]
    [EnableRateLimiting(Limites.Registro)]
    [RequestSizeLimit(10 * 1024 * 1024)]
    [EndpointSummary("Registrar el trabajo con su evidencia")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> RegistrarIntervencion(long casoId, [FromForm] SolicitudIntervencion solicitud, CancellationToken cancelacion)
    {
        if (!ValoresBd.TryDesdeBd<TipoEvidencia>(solicitud.TipoEvidencia, out var tipo))
            throw new ReglaNegocioException("El tipo de evidencia debe ser fotografia o acta_tecnica.");

        await gestor.RegistrarIntervencionAsync(
            casoId, TecnicoId, solicitud.TrabajoRealizado.Trim(), tipo, solicitud.Descripcion?.Trim(), solicitud.Fotos, cancelacion);
        return NoContent();
    }
}
