using System.Linq.Expressions;
using Fixa.Api.Datos;
using Fixa.Api.Dtos;
using Fixa.Api.Modelos;
using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Fixa.Api.Servicios.Cuadrillas;

public sealed class GestorCuadrillas(FixaDbContext db)
{
    private static readonly string[] Turnos = ["Mañana", "Tarde"];
    private static readonly string TipoTecnico = TipoUsuario.Tecnico.ABd();

    private static readonly Expression<Func<Cuadrilla, CuadrillaSalida>> Salida = c =>
        new CuadrillaSalida(c.Id, c.Nombre, c.Turno, c.UnidadId, c.Unidad.Nombre,
            c.Usuarios.Count(u => u.Rol == TipoTecnico));

    public async Task<List<CuadrillaSalida>> ListarAsync(long usuarioId, bool esAdministrador, CancellationToken cancelacion) =>
        await (await VisiblesAsync(usuarioId, esAdministrador, cancelacion))
            .OrderBy(c => c.UnidadId).ThenBy(c => c.Nombre)
            .Select(Salida).ToListAsync(cancelacion);

    public async Task<CuadrillaSalida> ObtenerAsync(long id, long usuarioId, bool esAdministrador, CancellationToken cancelacion) =>
        await (await VisiblesAsync(usuarioId, esAdministrador, cancelacion))
            .Where(c => c.Id == id).Select(Salida).FirstOrDefaultAsync(cancelacion) ?? throw NoExiste();

    public async Task<List<TecnicoSalida>> TecnicosAsync(long id, long usuarioId, bool esAdministrador, CancellationToken cancelacion)
    {
        if (!await (await VisiblesAsync(usuarioId, esAdministrador, cancelacion)).AnyAsync(c => c.Id == id, cancelacion))
            throw NoExiste();

        return await db.Usuarios.AsNoTracking()
            .Where(u => u.CuadrillaId == id && u.Rol == TipoTecnico)
            .OrderBy(u => u.Apellidos)
            .Select(u => new TecnicoSalida(u.Id, u.Nombres, u.Apellidos, u.Correo, u.Especialidad, u.Activo))
            .ToListAsync(cancelacion);
    }

    public async Task<CuadrillaSalida> CrearAsync(CuadrillaEntrada entrada, long usuarioId, bool esAdministrador, CancellationToken cancelacion)
    {
        var unidadId = await UnidadParaCrearAsync(entrada.UnidadId, usuarioId, esAdministrador, cancelacion);
        var nombre = entrada.Nombre.Trim();
        var turno = TurnoValido(entrada.Turno);
        await ExigirNombreLibreAsync(unidadId, nombre, idActual: null, cancelacion);

        var cuadrilla = new Cuadrilla { UnidadId = unidadId, Nombre = nombre, Turno = turno };
        db.Cuadrillas.Add(cuadrilla);
        await db.SaveChangesAsync(cancelacion);

        return await ObtenerAsync(cuadrilla.Id, usuarioId, esAdministrador, cancelacion);
    }

    public async Task EditarAsync(long id, CuadrillaEntrada entrada, long usuarioId, bool esAdministrador, CancellationToken cancelacion)
    {
        var cuadrilla = await (await VisiblesAsync(usuarioId, esAdministrador, cancelacion))
            .AsTracking().FirstOrDefaultAsync(c => c.Id == id, cancelacion) ?? throw NoExiste();
        var nombre = entrada.Nombre.Trim();
        var turno = TurnoValido(entrada.Turno);
        await ExigirNombreLibreAsync(cuadrilla.UnidadId, nombre, cuadrilla.Id, cancelacion);

        cuadrilla.Nombre = nombre;
        cuadrilla.Turno = turno;
        await db.SaveChangesAsync(cancelacion);
    }

    public async Task EliminarAsync(long id, long usuarioId, bool esAdministrador, CancellationToken cancelacion)
    {
        var cuadrilla = await (await VisiblesAsync(usuarioId, esAdministrador, cancelacion))
            .AsTracking().FirstOrDefaultAsync(c => c.Id == id, cancelacion) ?? throw NoExiste();
        if (await db.Usuarios.AnyAsync(u => u.CuadrillaId == id, cancelacion))
            throw new ReglaNegocioException("La cuadrilla tiene técnicos asignados; muévelos a otra cuadrilla antes de eliminarla.");
        if (await db.Programaciones.AnyAsync(p => p.CuadrillaId == id, cancelacion))
            throw new ReglaNegocioException("La cuadrilla ya tiene casos programados y forma parte del historial; no se puede eliminar.");

        db.Cuadrillas.Remove(cuadrilla);
        await db.SaveChangesAsync(cancelacion);
    }

    private async Task<IQueryable<Cuadrilla>> VisiblesAsync(long usuarioId, bool esAdministrador, CancellationToken cancelacion)
    {
        if (esAdministrador)
            return db.Cuadrillas.AsNoTracking();
        var unidad = await UnidadDelSupervisorAsync(usuarioId, cancelacion);
        return db.Cuadrillas.AsNoTracking().Where(c => c.UnidadId == unidad);
    }

    private async Task<long> UnidadParaCrearAsync(long? pedida, long usuarioId, bool esAdministrador, CancellationToken cancelacion)
    {
        if (!esAdministrador)
            return await UnidadDelSupervisorAsync(usuarioId, cancelacion);
        if (pedida is not long unidadId)
            throw new ReglaNegocioException("Indica la unidad de la cuadrilla.");
        if (!await db.UnidadesResponsables.AnyAsync(u => u.Id == unidadId, cancelacion))
            throw new ReglaNegocioException("La unidad indicada no existe.");
        return unidadId;
    }

    private async Task<long> UnidadDelSupervisorAsync(long usuarioId, CancellationToken cancelacion) =>
        await db.Usuarios.Where(u => u.Id == usuarioId).Select(u => u.UnidadId).FirstOrDefaultAsync(cancelacion)
            ?? throw new ReglaNegocioException("Tu cuenta no tiene una unidad asignada.");

    private async Task ExigirNombreLibreAsync(long unidadId, string nombre, long? idActual, CancellationToken cancelacion)
    {
        if (await db.Cuadrillas.AnyAsync(c => c.UnidadId == unidadId && c.Nombre == nombre && c.Id != idActual, cancelacion))
            throw new ConflictoUnicidadException("Ya existe una cuadrilla con ese nombre en la unidad.");
    }

    private static string TurnoValido(string turno) =>
        Turnos.FirstOrDefault(t => string.Equals(t, turno.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new ReglaNegocioException("El turno debe ser Mañana o Tarde.");

    private static NoEncontradoException NoExiste() => new("La cuadrilla no existe o no es de tu unidad.");
}
