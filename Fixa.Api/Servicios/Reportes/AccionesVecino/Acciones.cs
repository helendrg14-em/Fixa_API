using Fixa.Api.Configuracion;
using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Seguridad;
using Fixa.Api.Servicios.Casos;
using Fixa.Api.Servicios.Reportes.Validacion;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Fixa.Api.Servicios.Reportes.AccionesVecino;

public sealed class ConsultarSeguimiento(FixaDbContext db, VerificadorClave claves, IOptions<ReglasOptions> reglas) : AccionDelVecino<SeguimientoSalida>(db, claves)
{
    protected override async Task<SeguimientoSalida> RealizarAsync(long reporteId, CancellationToken cancelacion)
    {
        var rechazada = EstadoCaso.Rechazada.ABd();
        var aprobada = EstadoResolucion.Aprobada.ABd();
        var fotografia = TipoEvidencia.Fotografia.ABd();
        var reporte = await Db.Reportes.AsNoTracking()
            .Where(registro => registro.Id == reporteId)
            .Select(registro => new
            {
                registro.Codigo,
                registro.FechaRegistro,
                registro.EsApoyo,
                registro.Conformidad,
                registro.Caso.Estado,
                registro.Caso.FechaCierre,
                Categoria = registro.Caso.Categoria.Nombre,
                CodigoCategoria = registro.Caso.Categoria.Codigo,
                Unidad = registro.Caso.Unidad != null ? registro.Caso.Unidad.Nombre : null,
                UltimaActualizacion = registro.Caso.EventosHistorial.Max(evento => (DateTime?)evento.FechaHora),
                MotivoRechazo = registro.Caso.Estado != rechazada ? null : registro.Caso.EventosHistorial
                    .Where(evento => evento.EstadoNuevo == rechazada && evento.EstadoAnterior != rechazada)
                    .OrderByDescending(evento => evento.Id)
                    .Select(evento => evento.Motivo)
                    .FirstOrDefault(),
                Revision = registro.Caso.Reportes.SelectMany(otro => otro.SolicitudesRevision)
                    .OrderByDescending(solicitud => solicitud.Id)
                    .Select(solicitud => new RevisionSalida(solicitud.Estado, solicitud.Respuesta, solicitud.FechaResolucion))
                    .FirstOrDefault(),
                // Fotos del trabajo que el supervisor aprobó al cerrar el caso.
                FotosCierre = registro.Caso.Intervenciones
                    .Where(intervencion => intervencion.EstadoValidacion == aprobada)
                    .SelectMany(intervencion => intervencion.Evidencias)
                    .Where(evidencia => evidencia.Tipo == fotografia)
                    .Select(evidencia => evidencia.Url)
                    .ToList(),
            })
            .FirstAsync(cancelacion);

        var estado = ValoresBd.DesdeBd<EstadoCaso>(reporte.Estado);
        var revisionAbierta = estado == EstadoCaso.Cerrada ? reporte.FechaCierre?.AddDays(reglas.Value.DiasParaRevision) : null;
        return new SeguimientoSalida(
            reporte.Codigo,
            estado.Texto(),
            reporte.Categoria,
            reporte.Unidad,
            reporte.FechaRegistro,
            reporte.FechaCierre,
            reporte.UltimaActualizacion,
            reporte.EsApoyo,
            reporte.Conformidad,
            revisionAbierta,
            reporte.Revision,
            reporte.MotivoRechazo,
            reporte.CodigoCategoria,
            estado == EstadoCaso.Cerrada ? reporte.FotosCierre : []);
    }
}

public sealed class SolicitarRevisionCierre(FixaDbContext db, VerificadorClave claves, GestorCasos gestor, string motivo) : AccionDelVecino<bool>(db, claves)
{
    protected override async Task<bool> RealizarAsync(long reporteId, CancellationToken cancelacion)
    {
        await gestor.SolicitarRevisionAsync(reporteId, motivo, cancelacion);
        return true;
    }
}

public sealed class RegistrarConformidad(FixaDbContext db, VerificadorClave claves, GestorCasos gestor, bool conforme) : AccionDelVecino<bool>(db, claves)
{
    protected override async Task<bool> RealizarAsync(long reporteId, CancellationToken cancelacion)
    {
        await gestor.RegistrarConformidadAsync(reporteId, conforme, cancelacion);
        return true;
    }
}

public sealed class ActualizarDispositivo(FixaDbContext db, VerificadorClave claves, string? tokenDispositivo) : AccionDelVecino<bool>(db, claves)
{
    private readonly string? tokenLimpio = string.IsNullOrWhiteSpace(tokenDispositivo) ? null : tokenDispositivo.Trim();

    protected override Task RevisarReglasAsync(long reporteId, CancellationToken cancelacion)
    {
        new ValidarContacto().Exigir(new DatosAValidar(TokenDispositivo: tokenLimpio));
        return Task.CompletedTask;
    }

    protected override async Task<bool> RealizarAsync(long reporteId, CancellationToken cancelacion)
    {
        await Db.Reportes
            .Where(registro => registro.Id == reporteId)
            .ExecuteUpdateAsync(cambio => cambio.SetProperty(registro => registro.TokenDispositivo, tokenLimpio), cancelacion);
        return true;
    }
}
