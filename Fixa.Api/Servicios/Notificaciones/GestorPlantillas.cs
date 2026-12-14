using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Npgsql;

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
        ?? throw NoExiste();

    public async Task<PlantillaNotificacionSalida> CrearAsync(PlantillaNotificacionEntrada entrada, CancellationToken cancelacion)
    {
        var estado = EstadoValido(entrada.Estado);
        if (await db.PlantillasNotificacion.AnyAsync(p => p.Estado == estado, cancelacion))
            throw EstadoDuplicado(alEditar: false);

        var plantilla = new PlantillaNotificacion { Estado = estado };
        Aplicar(plantilla, entrada);
        db.PlantillasNotificacion.Add(plantilla);
        await GuardarAsync(alEditar: false, cancelacion);
        return new PlantillaNotificacionSalida(plantilla.Id, plantilla.Estado, plantilla.Titulo, plantilla.Cuerpo, plantilla.Activa, plantilla.FechaActualizacion);
    }

    public async Task EditarAsync(long id, PlantillaNotificacionEntrada entrada, CancellationToken cancelacion)
    {
        var plantilla = await db.PlantillasNotificacion.FirstOrDefaultAsync(p => p.Id == id, cancelacion) ?? throw NoExiste();
        var estado = EstadoValido(entrada.Estado);
        if (await db.PlantillasNotificacion.AnyAsync(p => p.Estado == estado && p.Id != id, cancelacion))
            throw EstadoDuplicado(alEditar: true);

        plantilla.Estado = estado;
        Aplicar(plantilla, entrada);
        await GuardarAsync(alEditar: true, cancelacion);
    }

    public async Task EliminarAsync(long id, CancellationToken cancelacion)
    {
        var plantilla = await db.PlantillasNotificacion.FirstOrDefaultAsync(p => p.Id == id, cancelacion) ?? throw NoExiste();
        db.PlantillasNotificacion.Remove(plantilla);
        await db.SaveChangesAsync(cancelacion);
    }

    private async Task GuardarAsync(bool alEditar, CancellationToken cancelacion)
    {
        try
        {
            await db.SaveChangesAsync(cancelacion);
        }
        catch (DbUpdateException error) when (error.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "plantillas_notificacion_estado_unique" })
        {
            throw EstadoDuplicado(alEditar);
        }
    }

    private static void Aplicar(PlantillaNotificacion plantilla, PlantillaNotificacionEntrada entrada)
    {
        plantilla.Titulo = entrada.Titulo.Trim();
        plantilla.Cuerpo = entrada.Cuerpo.Trim();
        plantilla.Activa = entrada.Activa;
        plantilla.FechaActualizacion = HoraBolivia.Ahora();
    }

    private static string EstadoValido(string estado) =>
        ValoresBd.TryDesdeBd<EstadoCaso>(estado.Trim(), out var valor)
            ? valor.ABd()
            : throw new ReglaNegocioException("El estado no existe.");

    private static ReglaNegocioException EstadoDuplicado(bool alEditar) => new(alEditar
        ? "Ese estado ya tiene otra plantilla."
        : "Ese estado ya tiene una plantilla; edítala en lugar de crear otra.");

    private static NoEncontradoException NoExiste() => new("La plantilla no existe.");
}
