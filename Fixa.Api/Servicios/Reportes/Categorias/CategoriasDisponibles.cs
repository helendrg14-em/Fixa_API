using Fixa.Api.Datos;
using Fixa.Api.Modelos;
using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Fixa.Api.Servicios.Reportes.Categorias;

public static class CategoriasDisponibles
{
    private static readonly string[] CodigosSoportados =
        [CodigoCategoria.Bache.ABd(), CodigoCategoria.Alumbrado.ABd(), CodigoCategoria.Residuos.ABd()];

    public static IQueryable<Categoria> Activas(FixaDbContext db) =>
        db.Categorias.AsNoTracking().Where(c => c.Activa && CodigosSoportados.Contains(c.Codigo));

    public static async Task<string> MensajeAsync(FixaDbContext db, CancellationToken cancelacion)
    {
        var codigos = await Activas(db).OrderBy(c => c.Id).Select(c => c.Codigo).ToListAsync(cancelacion);
        return codigos.Count == 0
            ? "No hay categorías disponibles."
            : $"La categoría debe ser {string.Join(", ", codigos)}.";
    }
}
