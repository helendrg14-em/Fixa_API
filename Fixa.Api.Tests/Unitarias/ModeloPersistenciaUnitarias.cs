using Fixa.Api.Datos;
using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;

namespace Fixa.Api.Tests.Unitarias;

public sealed class ModeloPersistenciaUnitarias
{
    private static FixaDbContext Contexto()
    {
        // Solo se inspeccionan metadatos y SQL generado, sin abrir una conexión.
        var opciones = new DbContextOptionsBuilder<FixaDbContext>()
            .UseNpgsql("Host=127.0.0.1;Port=54329;Database=solo_metadatos;Username=pruebas",
                npgsql => npgsql.UseNetTopologySuite()).Options;
        return new FixaDbContext(opciones);
    }

    [Fact]
    public void Todas_las_entidades_tienen_clave_primaria_y_relaciones_principales_restrictivas()
    {
        using var db = Contexto();
        var modelo = db.Model;
        var entidades = modelo.GetEntityTypes().ToList();

        Assert.Equal(20, entidades.Count);
        Assert.All(entidades, e => Assert.NotNull(e.FindPrimaryKey()));
        Relacion<Caso, Categoria>(modelo, "CategoriaId");
        Relacion<Caso, UnidadResponsable>(modelo, "UnidadId");
        Relacion<Reporte, Caso>(modelo, "CasoId");
        Relacion<Reporte, Distrito>(modelo, "DistritoId");
        Relacion<FotoReporte, Reporte>(modelo, "ReporteId");
        Relacion<EventoHistorial, Caso>(modelo, "CasoId");
        Relacion<Programacion, Cuadrilla>(modelo, "CuadrillaId");
        Relacion<Intervencion, Usuario>(modelo, "TecnicoId");
        Relacion<Evidencia, Intervencion>(modelo, "IntervencionId");
        Relacion<SolicitudRevision, Reporte>(modelo, "ReporteId");
    }

    [Fact]
    public void Modelo_conserva_unicidad_y_geometria_postgis()
    {
        using var db = Contexto();
        var reporte = db.Model.FindEntityType(typeof(Reporte))!;
        Assert.Contains(reporte.GetIndexes(), i => i.IsUnique && i.Properties.Single().Name == "Codigo");
        Assert.Contains(reporte.GetIndexes(), i => i.IsUnique && i.Properties.Single().Name == "ClaveIdempotencia");
        Assert.Equal("geometry(Point,4326)", reporte.FindProperty("Ubicacion")!.GetColumnType());

        var usuario = db.Model.FindEntityType(typeof(Usuario))!;
        Assert.Contains(usuario.GetIndexes(), i => i.IsUnique && i.Properties.Single().Name == "Correo");
        var plantilla = db.Model.FindEntityType(typeof(PlantillaNotificacion))!;
        Assert.Contains(plantilla.GetIndexes(), i => i.IsUnique && i.Properties.Single().Name == "Estado");
    }

    [Fact]
    public void Consultas_generadas_respetan_eliminacion_logica_y_postgis()
    {
        using var db = Contexto();
        Assert.Contains("eliminado_en IS NULL", db.Reportes.ToQueryString());
        Assert.Contains("eliminado_en IS NULL", db.Casos.ToQueryString());
        Assert.DoesNotContain("eliminado_en IS NULL", db.Reportes.IgnoreQueryFilters().ToQueryString());
        var punto = new Point(-63.18, -17.78) { SRID = 4326 };
        var consulta = db.Distritos.Where(d => d.Limite.Contains(punto)).ToQueryString();
        Assert.Contains("ST_Contains", consulta, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Migraciones_y_snapshot_coinciden_sin_crear_tablas_que_pertenecen_a_laravel()
    {
        using var db = Contexto();
        Assert.Contains(db.Database.GetMigrations(), m => m.EndsWith("_EsquemaDeLaravel", StringComparison.Ordinal));
        Assert.Contains(db.Database.GetMigrations(), m => m.EndsWith("_EliminacionDeReportes", StringComparison.Ordinal));
        Assert.False(db.Database.HasPendingModelChanges());
        var sql = db.GetService<IMigrator>().GenerateScript(options: MigrationsSqlGenerationOptions.Idempotent);
        Assert.Contains("plantillas_notificacion", sql);
        Assert.Contains("ALTER TABLE reportes ADD COLUMN IF NOT EXISTS eliminado_en", sql);
        Assert.DoesNotContain("CREATE TABLE usuarios", sql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("CREATE TABLE cuadrillas", sql, StringComparison.OrdinalIgnoreCase);
    }

    private static void Relacion<TDependiente, TPrincipal>(IModel modelo, string propiedad)
    {
        var entidad = modelo.FindEntityType(typeof(TDependiente))!;
        Assert.Contains(entidad.GetForeignKeys(), fk => fk.PrincipalEntityType.ClrType == typeof(TPrincipal)
            && fk.Properties.Single().Name == propiedad && fk.DeleteBehavior == DeleteBehavior.Restrict);
    }
}
