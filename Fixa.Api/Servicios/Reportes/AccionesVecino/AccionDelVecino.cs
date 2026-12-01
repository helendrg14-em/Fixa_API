using Fixa.Api.Datos;
using Fixa.Api.Modelos;
using Fixa.Api.Seguridad;
using Microsoft.EntityFrameworkCore;

namespace Fixa.Api.Servicios.Reportes.AccionesVecino;

public abstract class AccionDelVecino<TResultado>(FixaDbContext db)
{
    protected FixaDbContext Db => db;

    public async Task<TResultado> EjecutarAsync(string codigo, string clave, CancellationToken cancelacion)
    {
        var reporteId = await VerificarCodigoYClaveAsync(codigo, clave, cancelacion)
            ?? throw new AccesoVecinoDenegadoException();

        await RevisarReglasAsync(reporteId, cancelacion);
        return await RealizarAsync(reporteId, cancelacion);
    }

    protected virtual Task RevisarReglasAsync(long reporteId, CancellationToken cancelacion) => Task.CompletedTask;

    protected abstract Task<TResultado> RealizarAsync(long reporteId, CancellationToken cancelacion);

    private async Task<long?> VerificarCodigoYClaveAsync(string codigo, string clave, CancellationToken cancelacion)
    {
        var codigoNormalizado = codigo.Trim().ToUpperInvariant();
        var reporte = await db.Reportes.IgnoreQueryFilters().AsNoTracking()
            .Where(registro => registro.Codigo == codigoNormalizado)
            .Select(registro => new { registro.Id, registro.ClaveHash, registro.EliminadoEn })
            .FirstOrDefaultAsync(cancelacion);

        var claveCorrecta = VerificadorClave.Verificar(clave.Trim().ToUpperInvariant(), reporte?.ClaveHash, VerificadorClave.CostoClaveVecino);
        if (!claveCorrecta)
            return null;
        return reporte!.EliminadoEn is null ? reporte.Id : throw new ReglaNegocioException(CodigoSeguimiento.ReporteEliminado);
    }
}
