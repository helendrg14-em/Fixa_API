using Fixa.Api.Dominio;
using Fixa.Api.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Fixa.Api.Infraestructura.Datos;

/// <summary>
/// Tablas que crea la API con sus propias migraciones de EF Core (Datos/Migraciones). Las demás
/// tablas las crean las migraciones de Laravel.
/// </summary>
public partial class FixaDbContext
{
    public virtual DbSet<PlantillaNotificacion> PlantillasNotificacion { get; set; }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PlantillaNotificacion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("plantillas_notificacion_pkey");

            entity.ToTable("plantillas_notificacion");

            entity.HasIndex(e => e.Estado, "plantillas_notificacion_estado_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Estado)
                .HasMaxLength(25)
                .HasColumnName("estado");
            entity.Property(e => e.Titulo)
                .HasMaxLength(80)
                .HasColumnName("titulo");
            entity.Property(e => e.Cuerpo)
                .HasMaxLength(500)
                .HasColumnName("cuerpo");
            entity.Property(e => e.Activa).HasColumnName("activa");
            entity.Property(e => e.FechaActualizacion)
                .HasColumnType("timestamp(0) without time zone")
                .HasColumnName("fecha_actualizacion");

            entity.HasData(PlantillasIniciales());
        });
    }

    /// <summary>
    /// El mismo formato para todos los estados. {codigo} y {estado} se reemplazan al enviar. El
    /// título es el asunto del correo; en el push la app muestra FIXA con su logo y el cuerpo.
    /// </summary>
    private static IEnumerable<PlantillaNotificacion> PlantillasIniciales()
    {
        EstadoCaso[] estados =
        [
            EstadoCaso.Recibida, EstadoCaso.EnRevision, EstadoCaso.Asignada, EstadoCaso.Programada, EstadoCaso.EnAtencion,
            EstadoCaso.PendienteValidacion, EstadoCaso.Cerrada, EstadoCaso.Rechazada, EstadoCaso.Duplicada, EstadoCaso.Derivada,
        ];

        return estados.Select((estado, indice) => new PlantillaNotificacion
        {
            Id = indice + 1,
            Estado = estado.ABd(),
            Titulo = "FIXA: reporte {codigo}",
            Cuerpo = "Estado de tu Reporte: {estado}",
            Activa = true,
            FechaActualizacion = new DateTime(2026, 11, 28, 18, 0, 0),
        });
    }
}
