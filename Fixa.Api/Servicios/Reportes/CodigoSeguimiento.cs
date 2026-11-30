using System.Security.Cryptography;
using Fixa.Api.Datos;
using Fixa.Api.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Fixa.Api.Servicios.Reportes;

public static class CodigoSeguimiento
{
    private const string AlfabetoClave = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
    private const int LargoClave = 6;

    public static string NuevaClave() => RandomNumberGenerator.GetString(AlfabetoClave, LargoClave);

    public static async Task<ReporteRegistrado?> YaRegistradoAsync(FixaDbContext db, string? claveIdempotencia, CancellationToken cancelacion)
    {
        var codigo = await db.Reportes.AsNoTracking()
            .Where(reporte => reporte.ClaveIdempotencia == claveIdempotencia)
            .Select(reporte => reporte.Codigo)
            .FirstOrDefaultAsync(cancelacion);
        return codigo is null ? null : new ReporteRegistrado(codigo, Clave: null, YaExistia: true);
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
