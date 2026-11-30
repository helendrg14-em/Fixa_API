using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class EvidenciaConfiguracion : IEntityTypeConfiguration<Evidencia>
{
    public void Configure(EntityTypeBuilder<Evidencia> entity)
    {
        entity.HasKey(e => e.Id).HasName("evidencias_pkey");

        entity.ToTable("evidencias");

        entity.HasIndex(e => e.IntervencionId, "evidencias_intervencion_id_index");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.Descripcion)
            .HasMaxLength(200)
            .HasColumnName("descripcion");
        entity.Property(e => e.IntervencionId).HasColumnName("intervencion_id");
        entity.Property(e => e.Tipo)
            .HasMaxLength(15)
            .HasColumnName("tipo");
        entity.Property(e => e.Url)
            .HasMaxLength(500)
            .HasColumnName("url");

        entity.HasOne(d => d.Intervencion).WithMany(p => p.Evidencias)
            .HasForeignKey(d => d.IntervencionId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("evidencias_intervencion_id_foreign");
    }
}
