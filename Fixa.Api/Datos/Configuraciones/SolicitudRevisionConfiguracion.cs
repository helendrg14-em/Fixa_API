using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class SolicitudRevisionConfiguracion : IEntityTypeConfiguration<SolicitudRevision>
{
    public void Configure(EntityTypeBuilder<SolicitudRevision> entity)
    {
        entity.HasKey(e => e.Id).HasName("solicitudes_revision_pkey");

        entity.ToTable("solicitudes_revision");

        entity.HasIndex(e => e.ReporteId, "solicitudes_revision_reporte_id_index");

        entity.HasIndex(e => e.SupervisorId, "solicitudes_revision_supervisor_id_index");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.Estado)
            .HasMaxLength(15)
            .HasColumnName("estado");
        entity.Property(e => e.FechaResolucion)
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("fecha_resolucion");
        entity.Property(e => e.FechaSolicitud)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("fecha_solicitud");
        entity.Property(e => e.Motivo).HasColumnName("motivo");
        entity.Property(e => e.ReporteId).HasColumnName("reporte_id");
        entity.Property(e => e.Respuesta).HasColumnName("respuesta");
        entity.Property(e => e.SupervisorId).HasColumnName("supervisor_id");

        entity.HasOne(d => d.Reporte).WithMany(p => p.SolicitudesRevision)
            .HasForeignKey(d => d.ReporteId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("solicitudes_revision_reporte_id_foreign");

        entity.HasOne(d => d.Supervisor).WithMany(p => p.SolicitudesRevision)
            .HasForeignKey(d => d.SupervisorId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("solicitudes_revision_supervisor_id_foreign");
    }
}
