using System.ComponentModel.DataAnnotations;
using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Seguridad;
using Fixa.Api.Servicios.Auth;
using Fixa.Api.Servicios.Casos;
using Fixa.Api.Servicios.Fotos;
using Fixa.Api.Servicios.Reportes;
using Fixa.Api.Servicios.Reportes.Categorias;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fixa.Api.Controladores.Panel;

[ApiController]
[Authorize(Roles = Roles.Administrador)]
[Route("api/v1/panel/reportes")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
public class PanelReportesController(FixaDbContext db, IAlmacenFotos almacen, GestorCasos gestor, VerificadorClave claves, ValidadorFoto validador) : ControllerBase
{
    [HttpPost]
    [Consumes("multipart/form-data")]
    [EndpointSummary("Registrar un reporte por teléfono o en ventanilla")]
    [ProducesResponseType<ReporteRegistradoSalida>(StatusCodes.Status201Created)]
    [ProducesResponseType<ReporteRegistradoSalida>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Registrar([FromForm] SolicitudReporteAsistido solicitud, CancellationToken cancelacion)
    {
        if (!ValoresBd.TryDesdeBd<CanalOrigen>(solicitud.Canal, out var canal) || canal is not (CanalOrigen.Telefono or CanalOrigen.Presencial))
            throw new ReglaNegocioException("El canal debe ser telefono o presencial.");

        var codigo = ValoresBd.TryDesdeBd<CodigoCategoria>(solicitud.Categoria, out var valor) ? valor.ABd() : null;
        var categoria = await CategoriasDisponibles.Activas(db).FirstOrDefaultAsync(c => c.Codigo == codigo, cancelacion)
            ?? throw new ReglaNegocioException("La categoría no existe.");

        var resultado = await new ReporteBuilder(db, almacen, claves, validador, categoria, canal)
            .EnUbicacion(solicitud.Latitud, solicitud.Longitud)
            .ConTipo(solicitud.TipoIncidencia)
            .ConDescripcion(solicitud.Descripcion)
            .ConLuminarias(solicitud.NumeroLuminarias)
            .ConAvisoCobranza(solicitud.CodigoAvisoCobranza)
            .ConDireccion(solicitud.Direccion, solicitud.Referencia)
            .ConContacto(solicitud.CorreoContacto, token: null)
            .ConFotos(solicitud.Fotos)
            .ConClaveIdempotencia(solicitud.ClaveIdempotencia)
            .RegistradoPor(ServicioAutenticacion.Instancia.IdUsuario(User), solicitud.MotivoSinFoto)
            .RegistrarAsync(cancelacion);

        if (resultado.YaExistia)
            return Ok(new ReporteRegistradoSalida(resultado.Codigo, resultado.Clave, null, "Este reporte ya estaba registrado."));

        var casoId = await db.Reportes.Where(r => r.Codigo == resultado.Codigo).Select(r => r.CasoId).FirstAsync(cancelacion);
        return CreatedAtAction(nameof(CasosController.Detalle), "Casos", new { id = casoId },
            new ReporteRegistradoSalida(resultado.Codigo, resultado.Clave, casoId, "Entrega al vecino el código y la clave."));
    }

    [HttpDelete("{id:long}")]
    [EndpointSummary("Eliminar un reporte falso o inapropiado")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Eliminar(long id, [FromQuery, Required, StringLength(500, MinimumLength = 5)] string motivo, CancellationToken cancelacion)
    {
        await gestor.EliminarReporteAsync(id, ServicioAutenticacion.Instancia.IdUsuario(User), motivo.Trim(), cancelacion);
        return NoContent();
    }
}
