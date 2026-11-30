using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Fixa.Api.Datos;

public class FixaDbContext(DbContextOptions<FixaDbContext> options) : DbContext(options)
{
    public virtual DbSet<Caso> Casos { get; set; }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<ContadorCodigo> ContadoresCodigo { get; set; }

    public virtual DbSet<Cuadrilla> Cuadrillas { get; set; }

    public virtual DbSet<Derivacion> Derivaciones { get; set; }

    public virtual DbSet<Distrito> Distritos { get; set; }

    public virtual DbSet<EntidadExterna> EntidadesExternas { get; set; }

    public virtual DbSet<EventoHistorial> EventosHistorial { get; set; }

    public virtual DbSet<Evidencia> Evidencias { get; set; }

    public virtual DbSet<Feriado> Feriados { get; set; }

    public virtual DbSet<FotoReporte> FotosReporte { get; set; }

    public virtual DbSet<Intervencion> Intervenciones { get; set; }

    public virtual DbSet<MetaAtencion> MetasAtencion { get; set; }

    public virtual DbSet<Notificacion> Notificaciones { get; set; }

    public virtual DbSet<PlantillaNotificacion> PlantillasNotificacion { get; set; }

    public virtual DbSet<Programacion> Programaciones { get; set; }

    public virtual DbSet<Reporte> Reportes { get; set; }

    public virtual DbSet<SolicitudRevision> SolicitudesRevision { get; set; }

    public virtual DbSet<UnidadResponsable> UnidadesResponsables { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresExtension("fuzzystrmatch")
            .HasPostgresExtension("postgis")
            .HasPostgresExtension("tiger", "postgis_tiger_geocoder")
            .HasPostgresExtension("topology", "postgis_topology");

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FixaDbContext).Assembly);
    }
}
