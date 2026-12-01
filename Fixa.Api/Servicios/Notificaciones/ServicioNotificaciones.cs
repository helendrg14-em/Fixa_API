using Fixa.Api.Datos;
using Fixa.Api.Modelos;
using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Fixa.Api.Servicios.Notificaciones;

public sealed class ServicioNotificaciones(FixaDbContext db, IEnumerable<ICanalNotificacion> canales, ILogger<ServicioNotificaciones> log)
{
    private const string TituloPorDefecto = "FIXA: reporte {codigo}";
    private const string CuerpoPorDefecto = "Estado de tu Reporte: {estado}";

    public async Task NotificarAsync(EventoHistorial evento, EstadoCaso estado, IReadOnlyCollection<long> reporteIds, CancellationToken cancelacion)
    {
        var plantilla = await PlantillaAsync(estado, cancelacion);
        if (plantilla is { Activa: false })
            return;

        var reportes = await db.Reportes.AsNoTracking()
            .Where(r => reporteIds.Contains(r.Id))
            .Select(r => new { r.Id, r.Codigo, r.TokenDispositivo, r.CorreoContacto })
            .ToListAsync(cancelacion);

        foreach (var reporte in reportes)
        {
            var aviso = Redactar(plantilla, estado, reporte.Codigo);
            foreach (var canal in canales)
            {
                var destino = canal.Canal == CanalNotificacion.Push ? reporte.TokenDispositivo : reporte.CorreoContacto;
                if (string.IsNullOrWhiteSpace(destino))
                    continue;

                var entregada = await EntregarAsync(canal, destino, aviso, cancelacion);
                db.Notificaciones.Add(new Notificacion
                {
                    EventoId = evento.Id,
                    ReporteId = reporte.Id,
                    Canal = canal.Canal.ABd(),
                    Destino = destino,
                    FechaEnvio = entregada ? HoraBolivia.Ahora() : null,
                    EstadoEntrega = (entregada ? EstadoEntrega.Enviada : EstadoEntrega.NoEntregada).ABd(),
                });
            }
        }
        await db.SaveChangesAsync(cancelacion);
    }

    public async Task ReintentarAsync(Notificacion notificacion, CancellationToken cancelacion)
    {
        if (notificacion.EstadoEntrega != EstadoEntrega.NoEntregada.ABd())
            throw new ReglaNegocioException("Solo se pueden reintentar los avisos que no se entregaron.");

        var tipoCanal = ValoresBd.DesdeBd<CanalNotificacion>(notificacion.Canal);
        var canal = canales.FirstOrDefault(c => c.Canal == tipoCanal)
            ?? throw new ReglaNegocioException("El canal de este aviso no está disponible.");
        var destino = tipoCanal == CanalNotificacion.Push ? notificacion.Reporte.TokenDispositivo : notificacion.Reporte.CorreoContacto;
        if (string.IsNullOrWhiteSpace(destino))
            throw new ReglaNegocioException("El vecino ya no tiene un contacto registrado para este canal.");

        var estado = ValoresBd.DesdeBd<EstadoCaso>(notificacion.Evento.EstadoNuevo ?? notificacion.Evento.Caso.Estado);
        var aviso = Redactar(await PlantillaAsync(estado, cancelacion), estado, notificacion.Reporte.Codigo);

        var entregada = await EntregarAsync(canal, destino, aviso, cancelacion);
        notificacion.Destino = destino;
        notificacion.FechaEnvio = entregada ? HoraBolivia.Ahora() : null;
        notificacion.EstadoEntrega = (entregada ? EstadoEntrega.Enviada : EstadoEntrega.NoEntregada).ABd();
        await db.SaveChangesAsync(cancelacion);
    }

    /// <summary>Si un canal falla, el aviso queda como no entregado y los demás siguen su curso.</summary>
    private async Task<bool> EntregarAsync(ICanalNotificacion canal, string destino, Aviso aviso, CancellationToken cancelacion)
    {
        try
        {
            return await canal.EnviarAsync(destino, aviso, cancelacion);
        }
        catch (Exception error) when (!cancelacion.IsCancellationRequested)
        {
            log.LogError(error, "Falló el envío por {Canal}", canal.Canal);
            return false;
        }
    }

    private Task<PlantillaNotificacion?> PlantillaAsync(EstadoCaso estado, CancellationToken cancelacion)
    {
        var estadoBd = estado.ABd();
        return db.PlantillasNotificacion.AsNoTracking().FirstOrDefaultAsync(p => p.Estado == estadoBd, cancelacion);
    }

    private static Aviso Redactar(PlantillaNotificacion? plantilla, EstadoCaso estado, string codigo)
    {
        string Completar(string texto) => texto.Replace("{codigo}", codigo).Replace("{estado}", estado.Texto());
        return new Aviso(Completar(plantilla?.Titulo ?? TituloPorDefecto), Completar(plantilla?.Cuerpo ?? CuerpoPorDefecto));
    }
}
