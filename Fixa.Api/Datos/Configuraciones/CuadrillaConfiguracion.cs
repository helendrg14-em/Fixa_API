using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class CuadrillaConfiguracion : IEntityTypeConfiguration<Cuadrilla>
{
    public void Configure(EntityTypeBuilder<Cuadrilla> entity)
    {
        entity.HasKey(e => e.Id).HasName("cuadrillas_pkey");

        entity.ToTable("cuadrillas");

        entity.HasIndex(e => e.UnidadId, "cuadrillas_unidad_id_index");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.Nombre)
            .HasMaxLength(60)
            .HasColumnName("nombre");
        entity.Property(e => e.Turno)
            .HasMaxLength(10)
            .HasColumnName("turno");
        entity.Property(e => e.UnidadId).HasColumnName("unidad_id");

        entity.HasOne(d => d.Unidad).WithMany(p => p.Cuadrillas)
            .HasForeignKey(d => d.UnidadId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("cuadrillas_unidad_id_foreign");
    }
}
