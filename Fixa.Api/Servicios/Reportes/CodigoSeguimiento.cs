using System.Security.Cryptography;
using Fixa.Api.Datos;
using Fixa.Api.Modelos;
using Fixa.Api.Seguridad;
using Microsoft.EntityFrameworkCore;

namespace Fixa.Api.Servicios.Reportes;

public static class CodigoSeguimiento
{
    private const string AlfabetoClave = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
    private const int LargoClave = 6;

    // Solo quien envió el reporte conoce su clave de idempotencia: con una larga y reciente, el
    // reintento recibe una clave nueva, porque la primera respuesta pudo perderse en el camino.
    private const int LargoIdempotenciaSegura = 32;
    private static readonly TimeSpan PlazoReintento = TimeSpan.FromHours(24);

    public const string ReporteEliminado = "Este reporte fue eliminado por el administrador de FIXA.";

    public static string NuevaClave() => RandomNumberGenerator.GetString(AlfabetoClave, LargoClave);

    public static async Task<ReporteRegistrado?> YaRegistradoAsync(FixaDbContext db, VerificadorClave claves, string? claveIdempotencia, CancellationToken cancelacion)
    {
        var reporte = await db.Reportes.IgnoreQueryFilters().AsNoTracking()
            .Where(registro => registro.ClaveIdempotencia == claveIdempotencia)
            .Select(registro => new { registro.Id, registro.Codigo, registro.FechaRegistro, registro.EliminadoEn })
            .FirstOrDefaultAsync(cancelacion);
        if (reporte is null)
            return null;
        if (reporte.EliminadoEn is not null)
            throw new ReglaNegocioException(ReporteEliminado);
        if (claveIdempotencia!.Length < LargoIdempotenciaSegura || HoraBolivia.Ahora() - reporte.FechaRegistro > PlazoReintento)
            return new ReporteRegistrado(reporte.Codigo, Clave: null, YaExistia: true);

        var clave = NuevaClave();
        var hash = claves.HashVecino(clave);
        var actualizados = await db.Reportes.Where(registro => registro.Id == reporte.Id)
            .ExecuteUpdateAsync(cambio => cambio.SetProperty(registro => registro.ClaveHash, hash), cancelacion);
        if (actualizados != 1)
            throw new ReglaNegocioException(ReporteEliminado);
        return new ReporteRegistrado(reporte.Codigo, clave, YaExistia: true);
    }

    public static async Task<string> SiguienteAsync(FixaDbContext db, CancellationToken cancelacion)
    {
        var anio = HoraBolivia.Hoy().Year;
        var numero = await db.Database.SqlQuery<int>($"""
            INSERT INTO contadores_codigo (anio, ultimo) VALUES ({anio}, 1)
            ON CONFLICT (anio) DO UPDATE SET ultimo = contadores_codigo.ultimo + 1
            RETURNING ultimo AS "Value"
            """).ToListAsync(cancelacion);
        return $"FX-{anio}-{numero[0]:D6}";
    }
}
