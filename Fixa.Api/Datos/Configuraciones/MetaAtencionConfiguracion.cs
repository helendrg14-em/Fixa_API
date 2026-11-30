using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class MetaAtencionConfiguracion : IEntityTypeConfiguration<MetaAtencion>
{
    public void Configure(EntityTypeBuilder<MetaAtencion> entity)
    {
        entity.HasKey(e => e.Id).HasName("metas_atencion_pkey");

        entity.ToTable("metas_atencion");

        entity.HasIndex(e => e.CategoriaId, "metas_atencion_categoria_id_index");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.CategoriaId).HasColumnName("categoria_id");
        entity.Property(e => e.PlazoDiasHabiles).HasColumnName("plazo_dias_habiles");
        entity.Property(e => e.PlazoHoras).HasColumnName("plazo_horas");
        entity.Property(e => e.Prioridad)
            .HasMaxLength(10)
            .HasColumnName("prioridad");
        entity.Property(e => e.VigenteDesde).HasColumnName("vigente_desde");
        entity.Property(e => e.VigenteHasta).HasColumnName("vigente_hasta");

        entity.HasOne(d => d.Categoria).WithMany(p => p.MetasAtencion)
            .HasForeignKey(d => d.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("metas_atencion_categoria_id_foreign");
    }
}
