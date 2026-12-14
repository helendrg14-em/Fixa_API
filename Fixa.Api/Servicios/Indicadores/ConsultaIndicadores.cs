using Fixa.Api.Configuracion;
using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Modelos.Entidades;
using Fixa.Api.Servicios.Reportes.Categorias;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Fixa.Api.Servicios.Indicadores;

public sealed class ConsultaIndicadores(FixaDbContext db, IOptions<PaginacionOptions> paginacion)
{

    private static readonly string[] ocultosAlPublico = [EstadoCaso.Rechazada.ABd(), EstadoCaso.Duplicada.ABd()];

    public async Task<IndicadoresSalida> ResumenAsync(FiltroIndicadores filtro, long? unidadId, CancellationToken cancelacion)
    {
        var (casos, desde, hasta) = await FiltrarAsync(filtro, unidadId, cancelacion);
        var cerrada = EstadoCaso.Cerrada.ABd();

        var totales = await casos.GroupBy(_ => 1).Select(g => new
        {
            total = g.Count(),
            cerrados = g.Count(c => c.Estado == cerrada),
            cerradosDentroDeMeta = g.Count(c => c.Estado == cerrada && c.FechaObjetivo != null && c.FechaCierre <= c.FechaObjetivo),
            cerradosConMeta = g.Count(c => c.Estado == cerrada && c.FechaObjetivo != null),
            vencidosAbiertos = g.Count(c => c.Vencido && !EstadoCasoReglas.FinalesBd.Contains(c.Estado)),
            promedioHorasCierre = g.Where(c => c.Estado == cerrada && c.FechaCierre != null)
                .Average(c => (double?)(c.FechaCierre!.Value - c.FechaCreacion).TotalHours),
        }).FirstOrDefaultAsync(cancelacion);

        var porEstado = await casos.GroupBy(c => c.Estado)
            .Select(g => new { g.Key, Cantidad = g.Count() }).OrderByDescending(x => x.Cantidad)
            .Select(x => new ConteoPorEstado(x.Key, x.Cantidad)).ToListAsync(cancelacion);
        var porCategoria = await casos.GroupBy(c => c.Categoria.Nombre)
            .Select(g => new { g.Key, Cantidad = g.Count() }).OrderByDescending(x => x.Cantidad)
            .Select(x => new ConteoPorCategoria(x.Key, x.Cantidad)).ToListAsync(cancelacion);
        var porDistrito = await casos.SelectMany(c => c.Reportes.Where(r => !r.EsApoyo)).GroupBy(r => r.Distrito.Nombre)
            .Select(g => new { g.Key, Cantidad = g.Count() }).OrderByDescending(x => x.Cantidad)
            .Select(x => new ConteoPorDistrito(x.Key, x.Cantidad)).ToListAsync(cancelacion);

        return new IndicadoresSalida(
            new PeriodoSalida(desde, hasta),
            totales?.total,
            totales?.cerrados,
            totales?.vencidosAbiertos,
            totales?.cerradosDentroDeMeta,
            totales is { cerradosConMeta: > 0 }
                ? Math.Round(100.0 * totales.cerradosDentroDeMeta / totales.cerradosConMeta, 1)
                : null,
            totales?.promedioHorasCierre is double horas ? Math.Round(horas, 1) : null,
            porEstado,
            porCategoria,
            porDistrito);
    }

    public async Task<MapaSalida> MapaAsync(FiltroIndicadores filtro, long? unidadId, bool publico, CancellationToken cancelacion)
    {
        var (casos, _, _) = await FiltrarAsync(filtro, unidadId, cancelacion);
        if (publico)
            casos = casos.Where(c => !ocultosAlPublico.Contains(c.Estado));

        var puntos = await casos
            .SelectMany(c => c.Reportes.Where(r => !r.EsApoyo).Select(r => new
            {
                c.Id, categoria = c.Categoria.Codigo, c.Estado, c.Prioridad, c.Vencido, c.FechaCreacion,
                latitud = r.Ubicacion.Y, longitud = r.Ubicacion.X,
                foto = r.FotosReporte.OrderBy(f => f.Id).Select(f => f.Url).FirstOrDefault(),
            }))
            .OrderByDescending(p => p.FechaCreacion)
            .Take(paginacion.Value.MaximoPuntosMapa)
            .ToListAsync(cancelacion);

        return new MapaSalida("FeatureCollection", puntos.Select(p => new PuntoMapa(
            "Feature",
            new GeometriaPunto("Point", publico
                ? [Math.Round(p.longitud, 3), Math.Round(p.latitud, 3)]
                : [p.longitud, p.latitud]),
            publico
                ? new PropiedadesPublicas(p.categoria, ValoresBd.DesdeBd<EstadoCaso>(p.Estado).Texto(), p.foto)
                : new PropiedadesPanel(p.Id, p.categoria, p.Estado, p.Prioridad, p.Vencido))).ToList());
    }

    private async Task<(IQueryable<Caso> Casos, DateOnly Desde, DateOnly Hasta)> FiltrarAsync(FiltroIndicadores filtro, long? unidadId, CancellationToken cancelacion)
    {
        var opciones = paginacion.Value;
        var hasta = filtro.Hasta ?? HoraBolivia.Hoy();
        if (hasta == DateOnly.MaxValue || (filtro.Desde is null && hasta.DayNumber < opciones.DiasIndicadoresPorDefecto - 1))
            throw new ReglaNegocioException("El periodo indicado no es válido.");
        var desde = filtro.Desde ?? hasta.AddDays(-(opciones.DiasIndicadoresPorDefecto - 1));
        if (desde > hasta)
            throw new ReglaNegocioException("La fecha inicial no puede ser posterior a la final.");
        if (hasta.DayNumber - desde.DayNumber >= opciones.DiasIndicadoresMaximo)
            throw new ReglaNegocioException($"El periodo máximo es de {opciones.DiasIndicadoresMaximo} días.");

        var inicio = desde.ToDateTime(TimeOnly.MinValue);
        var fin = hasta.AddDays(1).ToDateTime(TimeOnly.MinValue);
        var casos = db.Casos.AsNoTracking().Where(c => c.FechaCreacion >= inicio && c.FechaCreacion < fin);

        if (unidadId is long unidad)
            casos = casos.Where(c => c.UnidadId == unidad);
        if (filtro.DistritoId is long distrito)
            casos = casos.Where(c => c.Reportes.Any(r => !r.EsApoyo && r.DistritoId == distrito));
        if (filtro.Categoria is not null)
        {
            if (!ValoresBd.TryDesdeBd<CodigoCategoria>(filtro.Categoria, out var categoria))
                throw new ReglaNegocioException(await CategoriasDisponibles.MensajeAsync(db, cancelacion));
            var codigo = categoria.ABd();
            casos = casos.Where(c => c.Categoria.Codigo == codigo);
        }
        return (casos, desde, hasta);
    }
}
