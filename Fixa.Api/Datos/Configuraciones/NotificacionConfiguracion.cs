using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class NotificacionConfiguracion : IEntityTypeConfiguration<Notificacion>
{
    public void Configure(EntityTypeBuilder<Notificacion> entity)
    {
        entity.HasKey(e => e.Id).HasName("notificaciones_pkey");

        entity.ToTable("notificaciones");

        entity.HasIndex(e => e.EventoId, "notificaciones_evento_id_index");

        entity.HasIndex(e => e.ReporteId, "notificaciones_reporte_id_index");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.Canal)
            .HasMaxLength(10)
            .HasColumnName("canal");
        entity.Property(e => e.Destino)
            .HasMaxLength(255)
            .HasColumnName("destino");
        entity.Property(e => e.EstadoEntrega)
            .HasMaxLength(15)
            .HasColumnName("estado_entrega");
        entity.Property(e => e.EventoId).HasColumnName("evento_id");
        entity.Property(e => e.FechaEnvio)
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("fecha_envio");
        entity.Property(e => e.ReporteId).HasColumnName("reporte_id");

        entity.HasOne(d => d.Evento).WithMany(p => p.Notificaciones)
            .HasForeignKey(d => d.EventoId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("notificaciones_evento_id_foreign");

        entity.HasOne(d => d.Reporte).WithMany(p => p.Notificaciones)
            .HasForeignKey(d => d.ReporteId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("notificaciones_reporte_id_foreign");
    }
}
