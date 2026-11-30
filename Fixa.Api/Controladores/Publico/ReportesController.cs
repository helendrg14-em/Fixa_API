using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Seguridad;
using Fixa.Api.Servicios.Casos;
using Fixa.Api.Servicios.Fotos;
using Fixa.Api.Servicios.Reportes;
using Fixa.Api.Servicios.Reportes.AccionesVecino;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Fixa.Api.Controladores.Publico;

[ApiController]
[AllowAnonymous]
[Route("api/v1/publico")]
public class ReportesController(FixaDbContext db, IAlmacenFotos almacen, GestorCasos gestor) : ControllerBase
{
    [HttpPost("reportes")]
    [Consumes("multipart/form-data")]
    [EnableRateLimiting(Limites.Registro)]
    [EndpointSummary("Registrar un reporte con fotos")]
    [ProducesResponseType<ReporteRegistradoSalida>(StatusCodes.Status201Created)]
    [ProducesResponseType<ReporteRegistradoSalida>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Registrar([FromForm] SolicitudReporte solicitud, CancellationToken cancelacion)
    {
        var codigo = ValoresBd.TryDesdeBd<CodigoCategoria>(solicitud.Categoria, out var valor) ? valor.ABd() : null;
        var categoria = await db.Categorias.AsNoTracking().FirstOrDefaultAsync(c => c.Codigo == codigo && c.Activa, cancelacion)
            ?? throw new ReglaNegocioException("La categoría no existe.");

        var resultado = await new ReporteBuilder(db, almacen, categoria, CanalOrigen.AppMovil)
            .EnUbicacion(solicitud.Latitud, solicitud.Longitud)
            .ConTipo(solicitud.TipoIncidencia)
            .ConDescripcion(solicitud.Descripcion)
            .ConLuminarias(solicitud.NumeroLuminarias)
            .ConAvisoCobranza(solicitud.CodigoAvisoCobranza)
            .ConDireccion(solicitud.Direccion, solicitud.Referencia)
            .ConContacto(solicitud.CorreoContacto, solicitud.TokenDispositivo)
            .ConFotos(solicitud.Fotos)
            .ConClaveIdempotencia(solicitud.ClaveIdempotencia)
            .RegistrarAsync(cancelacion);

        return resultado.YaExistia
            ? Ok(new ReporteRegistradoSalida(resultado.Codigo, null, null, "Este reporte ya estaba registrado."))
            : StatusCode(StatusCodes.Status201Created, new ReporteRegistradoSalida(resultado.Codigo, resultado.Clave, null, "Guarda tu código y tu clave para consultar el reporte."));
    }

    [HttpPost("seguimiento")]
    [EnableRateLimiting(Limites.Consulta)]
    [EndpointSummary("Consultar el estado de un reporte")]
    [ProducesResponseType<SeguimientoSalida>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<SeguimientoSalida>> Seguimiento(SolicitudSeguimiento solicitud, CancellationToken cancelacion) =>
        await new ConsultarSeguimiento(db).EjecutarAsync(solicitud.Codigo, solicitud.Clave, cancelacion);

    [HttpPost("revisiones")]
    [EnableRateLimiting(Limites.Consulta)]
    [EndpointSummary("Pedir la revisión de un cierre")]
    [ProducesResponseType<MensajeSalida>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> SolicitarRevision(SolicitudRevisionCierre solicitud, CancellationToken cancelacion)
    {
        await new SolicitarRevisionCierre(db, gestor, solicitud.Motivo.Trim())
            .EjecutarAsync(solicitud.Codigo, solicitud.Clave, cancelacion);
        return StatusCode(StatusCodes.Status201Created, new MensajeSalida("Recibimos tu solicitud. El supervisor la revisará."));
    }

    [HttpPost("conformidad")]
    [EnableRateLimiting(Limites.Consulta)]
    [EndpointSummary("Confirmar o no la solución")]
    [ProducesResponseType<MensajeSalida>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Conformidad(SolicitudConformidad solicitud, CancellationToken cancelacion)
    {
        var conforme = solicitud.Conforme!.Value;
        await new RegistrarConformidad(db, gestor, conforme).EjecutarAsync(solicitud.Codigo, solicitud.Clave, cancelacion);
        return Ok(new MensajeSalida(conforme
            ? "Gracias por confirmar la solución."
            : "Registramos que no estás conforme. Puedes pedir que se revise el cierre."));
    }

    [HttpPatch("dispositivo")]
    [EnableRateLimiting(Limites.Consulta)]
    [EndpointSummary("Guardar o quitar el celular de los avisos")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Dispositivo(SolicitudDispositivo solicitud, CancellationToken cancelacion)
    {
        await new ActualizarDispositivo(db, solicitud.TokenDispositivo).EjecutarAsync(solicitud.Codigo, solicitud.Clave, cancelacion);
        return NoContent();
    }
}
