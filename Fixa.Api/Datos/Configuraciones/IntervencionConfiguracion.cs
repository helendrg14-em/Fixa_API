using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class IntervencionConfiguracion : IEntityTypeConfiguration<Intervencion>
{
    public void Configure(EntityTypeBuilder<Intervencion> entity)
    {
        entity.HasKey(e => e.Id).HasName("intervenciones_pkey");

        entity.ToTable("intervenciones");

        entity.HasIndex(e => e.CasoId, "intervenciones_caso_id_index");

        entity.HasIndex(e => e.SupervisorId, "intervenciones_supervisor_id_index");

        entity.HasIndex(e => e.TecnicoId, "intervenciones_tecnico_id_index");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.CasoId).HasColumnName("caso_id");
        entity.Property(e => e.EstadoValidacion)
            .HasMaxLength(15)
            .HasColumnName("estado_validacion");
        entity.Property(e => e.Fecha)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("fecha");
        entity.Property(e => e.ObservacionValidacion).HasColumnName("observacion_validacion");
        entity.Property(e => e.SupervisorId).HasColumnName("supervisor_id");
        entity.Property(e => e.TecnicoId).HasColumnName("tecnico_id");
        entity.Property(e => e.TrabajoRealizado).HasColumnName("trabajo_realizado");

        entity.HasOne(d => d.Caso).WithMany(p => p.Intervenciones)
            .HasForeignKey(d => d.CasoId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("intervenciones_caso_id_foreign");

        entity.HasOne(d => d.Supervisor).WithMany(p => p.IntervencionesComoSupervisor)
            .HasForeignKey(d => d.SupervisorId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("intervenciones_supervisor_id_foreign");

        entity.HasOne(d => d.Tecnico).WithMany(p => p.IntervencionesComoTecnico)
            .HasForeignKey(d => d.TecnicoId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("intervenciones_tecnico_id_foreign");
    }
}
