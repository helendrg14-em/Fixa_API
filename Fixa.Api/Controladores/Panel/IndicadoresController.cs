using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Servicios.Auth;
using Fixa.Api.Servicios.Casos;
using Fixa.Api.Servicios.Indicadores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fixa.Api.Controladores.Panel;

[ApiController]
[Authorize(Roles = $"{Roles.Supervisor},{Roles.Administrador}")]
[Route("api/v1/panel")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
public class IndicadoresController(FixaDbContext db, ConsultaIndicadores consulta, ControlVencimientos vencimientos) : ControllerBase
{
    [HttpGet("indicadores")]
    [EndpointSummary("Consultar los indicadores")]
    [ProducesResponseType<IndicadoresSalida>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IndicadoresSalida>> Indicadores([FromQuery] FiltroIndicadores filtro, CancellationToken cancelacion)
    {
        await vencimientos.MarcarAsync(cancelacion);
        return await consulta.ResumenAsync(filtro, await AlcanceAsync(cancelacion), cancelacion);
    }

    [HttpGet("mapa")]
    [EndpointSummary("Consultar el mapa del panel")]
    [ProducesResponseType<MapaSalida>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MapaSalida>> Mapa([FromQuery] FiltroIndicadores filtro, CancellationToken cancelacion) =>
        await consulta.MapaAsync(filtro, await AlcanceAsync(cancelacion), publico: false, cancelacion);

    private async Task<long?> AlcanceAsync(CancellationToken cancelacion)
    {
        if (User.IsInRole(Roles.Administrador))
            return null;
        var id = ServicioAutenticacion.Instancia.IdUsuario(User);
        return await db.Usuarios.Where(u => u.Id == id).Select(u => u.UnidadId).FirstOrDefaultAsync(cancelacion)
            ?? throw new NoEncontradoException("Tu cuenta no tiene una unidad asignada.");
    }
}
