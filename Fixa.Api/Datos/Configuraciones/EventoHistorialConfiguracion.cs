using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class EventoHistorialConfiguracion : IEntityTypeConfiguration<EventoHistorial>
{
    public void Configure(EntityTypeBuilder<EventoHistorial> entity)
    {
        entity.HasKey(e => e.Id).HasName("eventos_historial_pkey");

        entity.ToTable("eventos_historial");

        entity.HasIndex(e => e.CasoId, "eventos_historial_caso_id_index");

        entity.HasIndex(e => e.UsuarioId, "eventos_historial_usuario_id_index");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.CasoId).HasColumnName("caso_id");
        entity.Property(e => e.Detalle).HasColumnName("detalle");
        entity.Property(e => e.EstadoAnterior)
            .HasMaxLength(25)
            .HasColumnName("estado_anterior");
        entity.Property(e => e.EstadoNuevo)
            .HasMaxLength(25)
            .HasColumnName("estado_nuevo");
        entity.Property(e => e.FechaHora)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("fecha_hora");
        entity.Property(e => e.Motivo).HasColumnName("motivo");
        entity.Property(e => e.Tipo)
            .HasMaxLength(20)
            .HasColumnName("tipo");
        entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");

        entity.HasOne(d => d.Caso).WithMany(p => p.EventosHistorial)
            .HasForeignKey(d => d.CasoId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("eventos_historial_caso_id_foreign");

        entity.HasOne(d => d.Usuario).WithMany(p => p.EventosHistorial)
            .HasForeignKey(d => d.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("eventos_historial_usuario_id_foreign");
    }
}
