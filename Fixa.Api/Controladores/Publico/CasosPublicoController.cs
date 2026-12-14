using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Seguridad;
using Fixa.Api.Servicios.Reportes;
using Fixa.Api.Servicios.Reportes.Categorias;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Fixa.Api.Controladores.Publico;

public sealed record CasoCercanoFila(long CasoId, string Estado, DateTime FechaCreacion, string TipoIncidencia, double DistanciaMetros, int Reportes, string? Foto);

[ApiController]
[AllowAnonymous]
[Route("api/v1/publico/casos")]
public class CasosPublicoController(FixaDbContext db) : ControllerBase
{
    private const int MaximoResultados = 10;

    [HttpGet("cercanos")]
    [EnableRateLimiting(Limites.Mapa)]
    [EndpointSummary("Buscar casos abiertos cerca de unas coordenadas")]
    [EndpointDescription("Recibe categoria, latitud y longitud como parámetros de consulta. Las coordenadas están expresadas en grados decimales; devuelve hasta diez casos cercanos sin datos personales.")]
    [ProducesResponseType<List<CasoCercanoPublico>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<List<CasoCercanoPublico>>> Cercanos([FromQuery] FiltroCercanos filtro, CancellationToken cancelacion)
    {
        if (!ValoresBd.TryDesdeBd<CodigoCategoria>(filtro.Categoria, out var categoria))
            throw new ReglaNegocioException("La categoría no existe.");

        var categoriaBd = categoria.ABd();
        var latitud = filtro.Latitud!.Value;
        var longitud = filtro.Longitud!.Value;

        var filas = await db.Database.SqlQuery<CasoCercanoFila>($"""
            SELECT caso.id AS "CasoId",
                   caso.estado AS "Estado",
                   caso.fecha_creacion AS "FechaCreacion",
                   (SELECT original.tipo_incidencia FROM reportes original
                     WHERE original.caso_id = caso.id AND original.eliminado_en IS NULL ORDER BY original.es_apoyo, original.id LIMIT 1) AS "TipoIncidencia",
                   MIN(ST_Distance(reporte.ubicacion::geography,
                                   ST_SetSRID(ST_MakePoint({longitud}, {latitud}), 4326)::geography)) AS "DistanciaMetros",
                   (SELECT count(*) FROM reportes todos WHERE todos.caso_id = caso.id AND todos.eliminado_en IS NULL)::int AS "Reportes",
                   (SELECT foto.url FROM reportes original JOIN fotos_reporte foto ON foto.reporte_id = original.id
                     WHERE original.caso_id = caso.id AND original.eliminado_en IS NULL ORDER BY original.es_apoyo, original.id, foto.id LIMIT 1) AS "Foto"
            FROM casos caso
            JOIN categorias categoria ON categoria.id = caso.categoria_id
            JOIN reportes reporte ON reporte.caso_id = caso.id
            WHERE categoria.codigo = {categoriaBd}
              AND categoria.activa
              AND reporte.eliminado_en IS NULL
              AND caso.estado <> ALL({EstadoCasoReglas.FinalesBd})
              AND ST_DWithin(reporte.ubicacion::geography,
                             ST_SetSRID(ST_MakePoint({longitud}, {latitud}), 4326)::geography,
                             categoria.radio_cercania_m)
            GROUP BY caso.id
            ORDER BY "DistanciaMetros"
            LIMIT {MaximoResultados}
            """).ToListAsync(cancelacion);

        var tiposDeLaCategoria = CreadorCategoria.Para(categoria).Tipos();
        return filas.Select(fila => new CasoCercanoPublico(
            fila.CasoId,
            ValoresBd.DesdeBd<EstadoCaso>(fila.Estado).Texto(),
            tiposDeLaCategoria.GetValueOrDefault(fila.TipoIncidencia, fila.TipoIncidencia),
            (int)Math.Round(fila.DistanciaMetros),
            fila.Reportes,
            DateOnly.FromDateTime(fila.FechaCreacion),
            fila.Foto)).ToList();
    }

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
        var resultado = await new RegistroApoyo(db).RegistrarAsync(new DatosApoyo(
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
