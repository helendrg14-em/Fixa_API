using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Fixa.Api.Servicios.Notificaciones;

public sealed class GestorPlantillas(FixaDbContext db)
{
    public Task<List<PlantillaNotificacionSalida>> ListarAsync(CancellationToken cancelacion) =>
        db.PlantillasNotificacion.AsNoTracking()
            .OrderBy(p => p.Id)
            .Select(p => new PlantillaNotificacionSalida(p.Id, p.Estado, p.Titulo, p.Cuerpo, p.Activa, p.FechaActualizacion))
            .ToListAsync(cancelacion);

    public async Task<PlantillaNotificacionSalida> ObtenerPorIdAsync(long id, CancellationToken cancelacion) =>
        await db.PlantillasNotificacion.AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PlantillaNotificacionSalida(p.Id, p.Estado, p.Titulo, p.Cuerpo, p.Activa, p.FechaActualizacion))
            .FirstOrDefaultAsync(cancelacion)
        ?? throw new NoEncontradoException("La plantilla no existe.");
}
