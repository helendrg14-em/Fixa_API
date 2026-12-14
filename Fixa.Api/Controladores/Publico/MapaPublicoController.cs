using Fixa.Api.Dtos;
using Fixa.Api.Seguridad;
using Fixa.Api.Servicios.Indicadores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Fixa.Api.Controladores.Publico;

[ApiController]
[AllowAnonymous]
[Route("api/v1/publico/mapa")]
public class MapaPublicoController(ConsultaIndicadores consulta) : ControllerBase
{
    [HttpGet]
    [EnableRateLimiting(Limites.Mapa)]
    [EndpointSummary("Consultar los casos del mapa público")]
    [EndpointDescription("Los filtros opcionales desde y hasta son fechas ISO, distritoId identifica un distrito y categoria filtra por código. Las coordenadas públicas se redondean y las propiedades no incluyen identificadores internos.")]
    [ProducesResponseType<MapaSalida>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<MapaSalida>> Mapa([FromQuery] FiltroIndicadores filtro, CancellationToken cancelacion) =>
        await consulta.MapaAsync(filtro, unidadId: null, publico: true, cancelacion);
}
