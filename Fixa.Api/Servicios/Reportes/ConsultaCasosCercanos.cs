using Fixa.Api.Configuracion;
using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Servicios.Reportes.Categorias;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Fixa.Api.Servicios.Reportes;

public sealed record CasoCercanoFila(long CasoId, string Estado, DateTime FechaCreacion, string TipoIncidencia, double DistanciaMetros, int Reportes, string? Foto, double Latitud, double Longitud);

public sealed class ConsultaCasosCercanos(FixaDbContext db, IOptions<PaginacionOptions> paginacion)
{

    public async Task<List<CasoCercanoPublico>> BuscarAsync(FiltroCercanos filtro, CancellationToken cancelacion)
    {
        if (!ValoresBd.TryDesdeBd<CodigoCategoria>(filtro.Categoria, out var categoria))
            throw new ReglaNegocioException("La categoría no existe.");

        if (!Coordenadas.SonValidas(filtro.Latitud, filtro.Longitud))
            throw new ReglaNegocioException("La ubicación no es válida.");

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
                     WHERE original.caso_id = caso.id AND original.eliminado_en IS NULL ORDER BY original.es_apoyo, original.id, foto.id LIMIT 1) AS "Foto",
                   (SELECT ST_Y(original.ubicacion) FROM reportes original
                     WHERE original.caso_id = caso.id AND original.eliminado_en IS NULL ORDER BY original.es_apoyo, original.id LIMIT 1) AS "Latitud",
                   (SELECT ST_X(original.ubicacion) FROM reportes original
                     WHERE original.caso_id = caso.id AND original.eliminado_en IS NULL ORDER BY original.es_apoyo, original.id LIMIT 1) AS "Longitud"
            FROM casos caso
            JOIN categorias categoria ON categoria.id = caso.categoria_id
            JOIN reportes reporte ON reporte.caso_id = caso.id
            WHERE categoria.codigo = {categoriaBd}
              AND categoria.activa
              AND reporte.eliminado_en IS NULL
              AND caso.eliminado_en IS NULL
              AND caso.estado <> ALL({EstadoCasoReglas.FinalesBd})
              AND ST_DWithin(reporte.ubicacion::geography,
                             ST_SetSRID(ST_MakePoint({longitud}, {latitud}), 4326)::geography,
                             categoria.radio_cercania_m)
            GROUP BY caso.id
            ORDER BY "DistanciaMetros", caso.id
            LIMIT {paginacion.Value.MaximoCercanosPublico}
            """).ToListAsync(cancelacion);

        var tiposDeLaCategoria = CreadorCategoria.Para(categoria).Tipos();
        return filas.Select(fila => new CasoCercanoPublico(
            fila.CasoId,
            ValoresBd.DesdeBd<EstadoCaso>(fila.Estado).Texto(),
            tiposDeLaCategoria.GetValueOrDefault(fila.TipoIncidencia, fila.TipoIncidencia),
            (int)Math.Round(fila.DistanciaMetros),
            fila.Reportes,
            DateOnly.FromDateTime(fila.FechaCreacion),
            fila.Foto,
            // Redondeado a 4 decimales (unos 10 m): sirve para el pin sin dar la ubicación exacta.
            Math.Round(fila.Latitud, 4),
            Math.Round(fila.Longitud, 4))).ToList();
    }
}
