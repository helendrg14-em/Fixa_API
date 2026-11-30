using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class CategoriaConfiguracion : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> entity)
    {
        entity.HasKey(e => e.Id).HasName("categorias_pkey");

        entity.ToTable("categorias");

        entity.HasIndex(e => e.Codigo, "categorias_codigo_unique").IsUnique();

        entity.HasIndex(e => e.Nombre, "categorias_nombre_unique").IsUnique();

        entity.HasIndex(e => e.UnidadId, "categorias_unidad_id_index");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.Activa)
            .HasDefaultValue(true)
            .HasColumnName("activa");
        entity.Property(e => e.Codigo)
            .HasMaxLength(20)
            .HasColumnName("codigo");
        entity.Property(e => e.Descripcion).HasColumnName("descripcion");
        entity.Property(e => e.Nombre)
            .HasMaxLength(60)
            .HasColumnName("nombre");
        entity.Property(e => e.RadioCercaniaM).HasColumnName("radio_cercania_m");
        entity.Property(e => e.UnidadId).HasColumnName("unidad_id");

        entity.HasOne(d => d.Unidad).WithMany(p => p.Categorias)
            .HasForeignKey(d => d.UnidadId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("categorias_unidad_id_foreign");
    }
}
