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
    public async Task<ActionResult<List<CasoCercanoPublico>>> Cercanos([FromQuery] FiltroCercanos filtro, CancellationToken cancelacion) =>
        await cercanos.BuscarAsync(filtro, cancelacion);

    [HttpPost("{casoId:long}/apoyos")]
    [EnableRateLimiting(Limites.Registro)]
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
