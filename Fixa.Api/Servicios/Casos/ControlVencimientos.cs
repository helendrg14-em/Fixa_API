 using Fixa.Api.Datos;
using Fixa.Api.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Fixa.Api.Servicios.Casos;

public sealed class ControlVencimientos(FixaDbContext db)
{
    public Task<int> MarcarAsync(CancellationToken cancelacion) =>
        db.Database.ExecuteSqlAsync($"""
            WITH ahora AS (SELECT LOCALTIMESTAMP(0) AS t),
            vencidos AS (
                UPDATE casos SET vencido = true
                WHERE NOT vencido
                  AND eliminado_en IS NULL
                  AND fecha_objetivo IS NOT NULL
                  AND fecha_objetivo < (SELECT t FROM ahora)
                  AND estado <> ALL({EstadoCasoReglas.FinalesBd})
                RETURNING id, estado
            )
            INSERT INTO eventos_historial (caso_id, fecha_hora, tipo, estado_anterior, estado_nuevo, detalle)
            SELECT id, (SELECT t FROM ahora), {TipoEvento.Vencimiento.ABd()}, estado, estado, 'Se cumplió la fecha objetivo y el caso sigue abierto.'
            FROM vencidos
            """, cancelacion);
}
