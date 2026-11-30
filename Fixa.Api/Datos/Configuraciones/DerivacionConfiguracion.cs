using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class DerivacionConfiguracion : IEntityTypeConfiguration<Derivacion>
{
    public void Configure(EntityTypeBuilder<Derivacion> entity)
    {
        entity.HasKey(e => e.Id).HasName("derivaciones_pkey");

        entity.ToTable("derivaciones");

        entity.HasIndex(e => e.CasoId, "derivaciones_caso_id_index");

        entity.HasIndex(e => e.EntidadId, "derivaciones_entidad_id_index");

        entity.HasIndex(e => e.ResponsableId, "derivaciones_responsable_id_index");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.CasoId).HasColumnName("caso_id");
        entity.Property(e => e.EntidadId).HasColumnName("entidad_id");
        entity.Property(e => e.EstadoSeguimiento)
            .HasMaxLength(25)
            .HasColumnName("estado_seguimiento");
        entity.Property(e => e.FechaDerivacion)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("fecha_derivacion");
        entity.Property(e => e.FechaRespuesta)
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("fecha_respuesta");
        entity.Property(e => e.Motivo).HasColumnName("motivo");
        entity.Property(e => e.ResponsableId).HasColumnName("responsable_id");
        entity.Property(e => e.RespuestaEntidad).HasColumnName("respuesta_entidad");

        entity.HasOne(d => d.Caso).WithMany(p => p.Derivaciones)
            .HasForeignKey(d => d.CasoId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("derivaciones_caso_id_foreign");

        entity.HasOne(d => d.Entidad).WithMany(p => p.Derivaciones)
            .HasForeignKey(d => d.EntidadId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("derivaciones_entidad_id_foreign");

        entity.HasOne(d => d.Responsable).WithMany(p => p.Derivaciones)
            .HasForeignKey(d => d.ResponsableId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("derivaciones_responsable_id_foreign");
    }
}
