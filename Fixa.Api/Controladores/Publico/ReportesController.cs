using Fixa.Api.Configuracion;
using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Seguridad;
using Fixa.Api.Servicios.Casos;
using Fixa.Api.Servicios.Fotos;
using Fixa.Api.Servicios.Reportes;
using Fixa.Api.Servicios.Reportes.AccionesVecino;
using Fixa.Api.Servicios.Reportes.Categorias;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Fixa.Api.Controladores.Publico;

[ApiController]
[AllowAnonymous]
[Route("api/v1/publico")]
public class ReportesController(FixaDbContext db, CargaFotos carga, GestorCasos gestor, VerificadorClave claves,
    ValidadorFoto validador, IOptions<ReglasOptions> reglas) : ControllerBase
{
    [HttpPost("reportes")]
    [Consumes("multipart/form-data")]
    [EnableRateLimiting(Limites.Registro)]
    [EndpointSummary("Registrar un reporte ciudadano con fotos")]
    [EndpointDescription("Recibe categoría, coordenadas de latitud y longitud, tipo, descripción, clave de idempotencia y fotos como multipart/form-data. Una clave repetida devuelve el reporte existente sin volver a entregar la clave de seguimiento.")]
    [ProducesResponseType<ReporteRegistradoSalida>(StatusCodes.Status201Created)]
    [ProducesResponseType<ReporteRegistradoSalida>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Registrar([FromForm] SolicitudReporte solicitud, CancellationToken cancelacion)
    {
        var codigo = ValoresBd.TryDesdeBd<CodigoCategoria>(solicitud.Categoria, out var valor) ? valor.ABd() : null;
        var categoria = await CategoriasDisponibles.Activas(db).FirstOrDefaultAsync(c => c.Codigo == codigo, cancelacion)
            ?? throw new ReglaNegocioException("La categoría no existe.");

        var resultado = await new ReporteBuilder(db, carga, claves, validador, categoria, CanalOrigen.AppMovil)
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
            ? Ok(new ReporteRegistradoSalida(resultado.Codigo, resultado.Clave, null, "Este reporte ya estaba registrado."))
            : StatusCode(StatusCodes.Status201Created, new ReporteRegistradoSalida(resultado.Codigo, resultado.Clave, null, "Guarda tu código y tu clave para consultar el reporte."));
    }

    [HttpPost("seguimiento")]
    [EnableRateLimiting(Limites.Consulta)]
    [EndpointSummary("Consultar el seguimiento de un reporte")]
    [EndpointDescription("Envía en el cuerpo JSON el código y la clave de seguimiento entregados al registrar el reporte. No requiere JWT ni incluye datos de contacto del vecino.")]
    [ProducesResponseType<SeguimientoSalida>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<SeguimientoSalida>> Seguimiento(SolicitudSeguimiento solicitud, CancellationToken cancelacion) =>
        await new ConsultarSeguimiento(db, claves, reglas).EjecutarAsync(solicitud.Codigo, solicitud.Clave, cancelacion);

    [HttpPost("revisiones")]
    [EnableRateLimiting(Limites.Consulta)]
    [EndpointSummary("Solicitar la revisión de un cierre")]
    [EndpointDescription("Envía el código y la clave del reporte junto con el motivo de revisión. Devuelve 201 cuando recibe la solicitud; no requiere JWT.")]
    [ProducesResponseType<MensajeSalida>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> SolicitarRevision(SolicitudRevisionCierre solicitud, CancellationToken cancelacion)
    {
        await new SolicitarRevisionCierre(db, claves, gestor, solicitud.Motivo.Trim())
            .EjecutarAsync(solicitud.Codigo, solicitud.Clave, cancelacion);
        return StatusCode(StatusCodes.Status201Created, new MensajeSalida("Recibimos tu solicitud. El supervisor la revisará."));
    }

    [HttpPost("conformidad")]
    [EnableRateLimiting(Limites.Consulta)]
    [EndpointSummary("Registrar la conformidad con la solución")]
    [EndpointDescription("Envía el código y la clave del reporte y el valor booleano conforme. Devuelve un mensaje y no requiere JWT.")]
    [ProducesResponseType<MensajeSalida>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Conformidad(SolicitudConformidad solicitud, CancellationToken cancelacion)
    {
        var conforme = solicitud.Conforme!.Value;
        await new RegistrarConformidad(db, claves, gestor, conforme).EjecutarAsync(solicitud.Codigo, solicitud.Clave, cancelacion);
        return Ok(new MensajeSalida(conforme
            ? "Gracias por confirmar la solución."
            : "Registramos que no estás conforme. Puedes pedir que se revise el cierre."));
    }

    [HttpPatch("dispositivo")]
    [EnableRateLimiting(Limites.Consulta)]
    [EndpointSummary("Actualizar el dispositivo para recibir avisos")]
    [EndpointDescription("Envía el código y la clave del reporte junto con el token del dispositivo. El token puede ser null para quitar el dispositivo. Devuelve 204 y no requiere JWT.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Dispositivo(SolicitudDispositivo solicitud, CancellationToken cancelacion)
    {
        await new ActualizarDispositivo(db, claves, solicitud.TokenDispositivo).EjecutarAsync(solicitud.Codigo, solicitud.Clave, cancelacion);
        return NoContent();
    }
}
