using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class ProgramacionConfiguracion : IEntityTypeConfiguration<Programacion>
{
    public void Configure(EntityTypeBuilder<Programacion> entity)
    {
        entity.HasKey(e => e.Id).HasName("programaciones_pkey");

        entity.ToTable("programaciones");

        entity.HasIndex(e => e.CasoId, "programaciones_caso_id_index");

        entity.HasIndex(e => e.CuadrillaId, "programaciones_cuadrilla_id_index");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.CasoId).HasColumnName("caso_id");
        entity.Property(e => e.CuadrillaId).HasColumnName("cuadrilla_id");
        entity.Property(e => e.FechaPrevista).HasColumnName("fecha_prevista");
        entity.Property(e => e.MotivoReprogramacion)
            .HasMaxLength(200)
            .HasColumnName("motivo_reprogramacion");
        entity.Property(e => e.Vigente)
            .HasDefaultValue(true)
            .HasColumnName("vigente");

        entity.HasOne(d => d.Caso).WithMany(p => p.Programaciones)
            .HasForeignKey(d => d.CasoId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("programaciones_caso_id_foreign");

        entity.HasOne(d => d.Cuadrilla).WithMany(p => p.Programaciones)
            .HasForeignKey(d => d.CuadrillaId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("programaciones_cuadrilla_id_foreign");
    }
}
