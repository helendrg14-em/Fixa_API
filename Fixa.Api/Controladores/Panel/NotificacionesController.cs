using Fixa.Api.Configuracion;
using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Modelos.Entidades;
using Fixa.Api.Servicios.Auth;
using Fixa.Api.Servicios.Notificaciones;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Fixa.Api.Controladores.Panel;

[ApiController]
[Authorize(Roles = $"{Roles.Supervisor},{Roles.Administrador}")]
[Route("api/v1/panel/notificaciones")]
[Produces("application/json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
public sealed class NotificacionesController(FixaDbContext db, ServicioNotificaciones servicio,
    IOptions<PaginacionOptions> paginacion) : ControllerBase
{

    [HttpGet]
    [EndpointSummary("Listar los avisos enviados")]
    [EndpointDescription("Filtros opcionales: estadoEntrega (pendiente, enviada o no_entregada) y casoId. La lista se limita a 200 avisos visibles para el usuario.")]
    [ProducesResponseType<List<NotificacionSalida>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<List<NotificacionSalida>> Listar(string? estadoEntrega, long? casoId, CancellationToken cancelacion)
    {
        var consulta = await VisiblesAsync(cancelacion);
        if (estadoEntrega is not null)
        {
            if (!ValoresBd.TryDesdeBd<EstadoEntrega>(estadoEntrega, out var estado))
                throw new ReglaNegocioException("El estado de entrega debe ser pendiente, enviada o no_entregada.");
            var estadoBd = estado.ABd();
            consulta = consulta.Where(n => n.EstadoEntrega == estadoBd);
        }
        if (casoId is long caso)
            consulta = consulta.Where(n => n.Reporte.CasoId == caso);

        return await consulta.OrderByDescending(n => n.Id).Take(paginacion.Value.MaximoNotificaciones).Select(Salida).ToListAsync(cancelacion);
    }

    [HttpGet("{id:long}")]
    [EndpointSummary("Consultar un aviso por ID")]
    [EndpointDescription("El administrador consulta cualquier aviso; el supervisor solo consulta avisos de su unidad. La respuesta no expone correo ni token del vecino.")]
    [ProducesResponseType<NotificacionSalida>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<NotificacionSalida> ObtenerPorId(long id, CancellationToken cancelacion) =>
        await (await VisiblesAsync(cancelacion)).Where(n => n.Id == id).Select(Salida).FirstOrDefaultAsync(cancelacion)
            ?? throw NoExiste();

    [HttpPost("{id:long}/reintento")]
    [EndpointSummary("Reintentar un aviso que no se entregó")]
    [EndpointDescription("Reintenta el aviso visible para el usuario y devuelve su estado actualizado sin exponer datos de contacto del vecino.")]
    [ProducesResponseType<NotificacionSalida>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<NotificacionSalida> Reintentar(long id, CancellationToken cancelacion)
    {
        if (!await (await VisiblesAsync(cancelacion)).AnyAsync(n => n.Id == id, cancelacion))
            throw NoExiste();

        var notificacion = await db.Notificaciones
            .Include(n => n.Reporte)
            .Include(n => n.Evento).ThenInclude(e => e.Caso)
            .FirstAsync(n => n.Id == id, cancelacion);
        await servicio.ReintentarAsync(notificacion, cancelacion);
        return await ObtenerPorId(id, cancelacion);
    }

    private static readonly System.Linq.Expressions.Expression<Func<Notificacion, NotificacionSalida>> Salida = n =>
        new NotificacionSalida(n.Id, n.Reporte.CasoId, n.Reporte.Codigo, n.Evento.EstadoNuevo ?? n.Evento.Caso.Estado,
            n.Canal, n.EstadoEntrega, n.Evento.FechaHora, n.FechaEnvio);

    private async Task<IQueryable<Notificacion>> VisiblesAsync(CancellationToken cancelacion)
    {
        var consulta = db.Notificaciones.AsNoTracking();
        if (User.IsInRole(Roles.Administrador))
            return consulta;

        var id = ServicioAutenticacion.Instancia.IdUsuario(User);
        var unidad = await db.Usuarios.Where(u => u.Id == id).Select(u => u.UnidadId).FirstOrDefaultAsync(cancelacion);
        return consulta.Where(n => unidad != null && n.Reporte.Caso.UnidadId == unidad);
    }

    private static NoEncontradoException NoExiste() => new("El aviso no existe o no es de tu unidad.");
}
