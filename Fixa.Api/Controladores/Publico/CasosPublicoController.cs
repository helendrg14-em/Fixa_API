using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Seguridad;
using Fixa.Api.Servicios.Reportes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Fixa.Api.Controladores.Publico;

[ApiController]
[AllowAnonymous]
[Route("api/v1/publico/casos")]
public class CasosPublicoController(FixaDbContext db, ConsultaCasosCercanos cercanos, VerificadorClave claves) : ControllerBase
{
    [HttpGet("cercanos")]
    [EnableRateLimiting(Limites.Mapa)]
    [EndpointSummary("Buscar casos abiertos cerca de unas coordenadas")]
    [EndpointDescription("Recibe categoria, latitud y longitud como parámetros de consulta. Las coordenadas están expresadas en grados decimales; devuelve hasta diez casos cercanos sin datos personales.")]
    [ProducesResponseType<List<CasoCercanoPublico>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<List<CasoCercanoPublico>>> Cercanos([FromQuery] FiltroCercanos filtro, CancellationToken cancelacion) =>
        await cercanos.BuscarAsync(filtro, cancelacion);

    [HttpPost("{casoId:long}/apoyos")]
    [EnableRateLimiting(Limites.Registro)]
    [EndpointSummary("Apoyar un caso cercano")]
    [EndpointDescription("Envía latitud, longitud, clave de idempotencia y, opcionalmente, correo y token de dispositivo. En el primer registro devuelve la clave de seguimiento; una repetición idempotente puede omitirla.")]
    [ProducesResponseType<ReporteRegistradoSalida>(StatusCodes.Status201Created)]
    [ProducesResponseType<ReporteRegistradoSalida>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Apoyar(long casoId, SolicitudApoyo solicitud, CancellationToken cancelacion)
    {
        var resultado = await new RegistroApoyo(db, claves).RegistrarAsync(new DatosApoyo(
            casoId,
            solicitud.Latitud!.Value,
            solicitud.Longitud!.Value,
            solicitud.ClaveIdempotencia,
            solicitud.CorreoContacto,
            solicitud.TokenDispositivo), cancelacion);

        return resultado.YaExistia
            ? Ok(new ReporteRegistradoSalida(resultado.Codigo, resultado.Clave, null, "Este apoyo ya estaba registrado."))
            : StatusCode(StatusCodes.Status201Created, new ReporteRegistradoSalida(resultado.Codigo, resultado.Clave, null, "Gracias por apoyar. Guarda tu código y tu clave para seguir el caso."));
    }
}
