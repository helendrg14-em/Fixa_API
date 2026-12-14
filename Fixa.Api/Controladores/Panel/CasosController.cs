using System.ComponentModel.DataAnnotations;
using Fixa.Api.Configuracion;
using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Servicios.Auth;
using Fixa.Api.Servicios.Casos;
using Fixa.Api.Servicios.Reportes.Categorias;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Fixa.Api.Controladores.Panel;

[ApiController]
[Authorize(Roles = $"{Roles.Supervisor},{Roles.Administrador}")]
[Route("api/v1/panel/casos")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
public class CasosController(FixaDbContext db, GestorCasos gestor, ControlVencimientos vencimientos,
    ConsultaDuplicados duplicados, IOptions<PaginacionOptions> paginacion) : ControllerBase
{

    private long SupervisorId => ServicioAutenticacion.Instancia.IdUsuario(User);

    private bool EsAdministrador => User.IsInRole(Roles.Administrador);

    private Task<long?> UnidadAsync(CancellationToken cancelacion) =>
        db.Usuarios.Where(u => u.Id == SupervisorId).Select(u => u.UnidadId).FirstOrDefaultAsync(cancelacion);

    [HttpGet]
    [EndpointSummary("Listar los casos")]
    [ProducesResponseType<List<CasoResumen>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<List<CasoResumen>>> Bandeja(string? estado, [Range(1, 1000)] int pagina = 1, CancellationToken cancelacion = default)
    {
        await vencimientos.MarcarAsync(cancelacion);
        var unidad = await UnidadAsync(cancelacion);
        var esAdmin = EsAdministrador;
        var consulta = db.Casos.AsNoTracking().Where(c => (esAdmin || (unidad != null && c.UnidadId == unidad)));
        if (estado is not null)
        {
            if (!ValoresBd.TryDesdeBd<EstadoCaso>(estado, out var filtro))
                throw new ReglaNegocioException("El estado no existe.");
            consulta = consulta.Where(c => c.Estado == filtro.ABd());
        }

        var tamanoPagina = paginacion.Value.TamanoPaginaCasos;
        var casos = await consulta
            .OrderByDescending(c => c.Vencido).ThenBy(c => c.FechaObjetivo).ThenBy(c => c.Id)
            .Skip((pagina - 1) * tamanoPagina).Take(tamanoPagina)
            .Select(c => new CasoResumen(c.Id, c.Estado, c.Prioridad, c.Categoria.Nombre, c.FechaCreacion, c.FechaObjetivo, c.Vencido, c.Reportes.Count))
            .ToListAsync(cancelacion);
        return casos;
    }

    [HttpGet("{id:long}")]
    [EndpointSummary("Consultar un caso con su historial")]
    [ProducesResponseType<CasoDetalle>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CasoDetalle>> Detalle(long id, CancellationToken cancelacion)
    {
        var unidad = await UnidadAsync(cancelacion);
        var esAdmin = EsAdministrador;
        var caso = await db.Casos.AsNoTracking()
            .Where(c => c.Id == id && (esAdmin || (unidad != null && c.UnidadId == unidad)))
            .Select(c => new CasoDetalle(
                c.Id, c.Estado, c.Prioridad, c.JustificacionPrioridad, c.FechaCreacion, c.FechaObjetivo, c.FechaCierre, c.Vencido,
                c.RequiereVerificacionCampo,
                c.Categoria.Nombre,
                c.Reportes.Select(r => new ReporteDelCaso(
                    r.Codigo, r.TipoIncidencia, r.Descripcion, r.Direccion, r.Referencia, r.NumeroLuminarias, r.EsApoyo, r.FechaRegistro,
                    r.Ubicacion.Y, r.Ubicacion.X,
                    r.FotosReporte.Select(f => f.Url).ToList())).ToList(),
                c.EventosHistorial.OrderBy(e => e.FechaHora)
                    .Select(e => new EventoDelCaso(e.FechaHora, e.Tipo, e.EstadoAnterior, e.EstadoNuevo, e.Detalle, e.Motivo)).ToList(),
                c.Intervenciones.Select(i => new IntervencionDelCaso(i.Id, i.Fecha, i.TrabajoRealizado, i.EstadoValidacion,
                    i.Evidencias.Select(e => new EvidenciaSalida(e.Tipo, e.Url)).ToList())).ToList()))
            .FirstOrDefaultAsync(cancelacion);
        return caso ?? throw new NoEncontradoException("El caso no existe o no es de tu unidad.");
    }

    [HttpPatch("{id:long}/estado")]
    [EndpointSummary("Pasar un caso a revisión o rechazarlo")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CambiarEstado(long id, SolicitudEstado solicitud, CancellationToken cancelacion)
    {
        if (!ValoresBd.TryDesdeBd<EstadoCaso>(solicitud.Estado, out var estado))
            throw new ReglaNegocioException("El estado no existe.");
        await gestor.CambiarEstadoAsync(id, SupervisorId, estado, solicitud.Motivo, cancelacion);
        return NoContent();
    }

    [HttpPatch("{id:long}/prioridad")]
    [EndpointSummary("Clasificar la prioridad de un caso")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ClasificarPrioridad(long id, SolicitudPrioridad solicitud, CancellationToken cancelacion)
    {
        if (!ValoresBd.TryDesdeBd<Prioridad>(solicitud.Prioridad, out var prioridad))
            throw new ReglaNegocioException("La prioridad debe ser critica, alta, media o baja.");
        await gestor.ClasificarPrioridadAsync(id, SupervisorId, prioridad, solicitud.Justificacion.Trim(), cancelacion);
        return NoContent();
    }

    [HttpPost("{id:long}/programaciones")]
    [EndpointSummary("Programar o reprogramar una cuadrilla")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Programar(long id, SolicitudProgramacion solicitud, CancellationToken cancelacion)
    {
        await gestor.ProgramarAsync(id, SupervisorId, solicitud.CuadrillaId, solicitud.Fecha!.Value, solicitud.MotivoReprogramacion?.Trim(), cancelacion);
        return NoContent();
    }

    [HttpPost("{id:long}/derivaciones")]
    [EndpointSummary("Derivar un caso a otra entidad")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Derivar(long id, SolicitudDerivacion solicitud, CancellationToken cancelacion)
    {
        await gestor.DerivarAsync(id, SupervisorId, solicitud.EntidadId, solicitud.Motivo.Trim(), cancelacion);
        return NoContent();
    }

    [HttpPatch("{id:long}/categoria")]
    [EndpointSummary("Corregir la categoría de un caso")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reclasificar(long id, SolicitudCategoria solicitud, CancellationToken cancelacion)
    {
        if (!ValoresBd.TryDesdeBd<CodigoCategoria>(solicitud.Categoria, out var categoria))
            throw new ReglaNegocioException(await CategoriasDisponibles.MensajeAsync(db, cancelacion));
        await gestor.ReclasificarAsync(id, SupervisorId, categoria, solicitud.Motivo.Trim(), cancelacion);
        return NoContent();
    }

    [HttpGet("{id:long}/cercanos")]
    [EndpointSummary("Buscar posibles casos duplicados")]
    [ProducesResponseType<List<CasoCercano>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<CasoCercano>>> Cercanos(long id, CancellationToken cancelacion) =>
        await duplicados.BuscarAsync(id, await UnidadAsync(cancelacion), EsAdministrador, cancelacion);

    [HttpPost("{id:long}/vinculacion")]
    [EndpointSummary("Vincular un caso duplicado al principal")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Vincular(long id, SolicitudVinculacion solicitud, CancellationToken cancelacion)
    {
        await gestor.VincularAsync(id, SupervisorId, solicitud.CasoPrincipalId, solicitud.Motivo?.Trim(), cancelacion);
        return NoContent();
    }

    [HttpGet("revisiones")]
    [EndpointSummary("Listar las solicitudes de revisión pendientes")]
    [ProducesResponseType<List<RevisionPendiente>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RevisionPendiente>>> Revisiones(CancellationToken cancelacion)
    {
        var unidad = await UnidadAsync(cancelacion);
        var esAdmin = EsAdministrador;
        var pendientes = await db.SolicitudesRevision.AsNoTracking()
            .Where(s => s.Estado == EstadoResolucion.Pendiente.ABd() && (esAdmin || (unidad != null && s.Reporte.Caso.UnidadId == unidad)))
            .OrderBy(s => s.FechaSolicitud)
            .Select(s => new RevisionPendiente(s.Id, s.Reporte.CasoId, s.Reporte.Codigo, s.Motivo, s.FechaSolicitud, s.Reporte.Caso.FechaCierre))
            .ToListAsync(cancelacion);
        return pendientes;
    }

    [HttpPost("revisiones/{id:long}")]
    [EndpointSummary("Aceptar o rechazar una solicitud de revisión")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ResolverRevision(long id, SolicitudRespuestaRevision solicitud, CancellationToken cancelacion)
    {
        await gestor.ResolverRevisionAsync(id, SupervisorId, solicitud.Aceptar!.Value, solicitud.Respuesta?.Trim(), cancelacion);
        return NoContent();
    }

    [HttpPost("intervenciones/{id:long}/validacion")]
    [Authorize(Roles = Roles.Supervisor)]
    [EndpointSummary("Aprobar o rechazar el trabajo del técnico")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ValidarIntervencion(long id, SolicitudValidacion solicitud, CancellationToken cancelacion)
    {
        await gestor.ValidarIntervencionAsync(id, SupervisorId, solicitud.Aprobar!.Value, solicitud.Observacion?.Trim(), cancelacion);
        return NoContent();
    }
}
