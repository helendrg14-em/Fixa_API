using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Fixa.Api.Servicios.Casos;

public sealed class ConsultaDuplicados(FixaDbContext db)
{
    public async Task<List<CasoCercano>> BuscarAsync(long id, long? unidad, bool esAdmin, CancellationToken cancelacion)
    {
        if (!await db.Casos.AnyAsync(c => c.Id == id && (esAdmin || (unidad != null && c.UnidadId == unidad)), cancelacion))
            throw new NoEncontradoException("El caso no existe o no es de tu unidad.");

        var ids = await db.Database.SqlQuery<long>($"""
            SELECT DISTINCT otro.caso_id AS "Value"
            FROM reportes propio
            JOIN casos caso ON caso.id = propio.caso_id
            JOIN categorias cat ON cat.id = caso.categoria_id
            JOIN reportes otro ON otro.caso_id <> propio.caso_id
            JOIN casos candidato ON candidato.id = otro.caso_id
            WHERE propio.caso_id = {id}
              AND propio.eliminado_en IS NULL
              AND otro.eliminado_en IS NULL
              AND candidato.categoria_id = caso.categoria_id
              AND candidato.unidad_id IS NOT DISTINCT FROM caso.unidad_id
              AND candidato.eliminado_en IS NULL
              AND candidato.estado <> ALL({EstadoCasoReglas.FinalesBd})
              AND ST_DWithin(propio.ubicacion::geography, otro.ubicacion::geography, cat.radio_cercania_m)
            """).ToListAsync(cancelacion);

        var cercanos = await db.Casos.AsNoTracking()
            .Where(c => ids.Contains(c.Id) && (esAdmin || (unidad != null && c.UnidadId == unidad)))
            .OrderBy(c => c.FechaCreacion)
            .Select(c => new CasoCercano(c.Id, c.Estado, c.Prioridad, c.FechaCreacion, c.Reportes.Count))
            .ToListAsync(cancelacion);
        return cercanos;
    }
}
