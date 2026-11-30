using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class DistritoConfiguracion : IEntityTypeConfiguration<Distrito>
{
    public void Configure(EntityTypeBuilder<Distrito> entity)
    {
        entity.HasKey(e => e.Id).HasName("distritos_pkey");

        entity.ToTable("distritos");

        entity.HasIndex(e => e.Limite, "distritos_limite_spatialindex").HasMethod("gist");

        entity.HasIndex(e => e.Numero, "distritos_numero_unique").IsUnique();

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.Limite)
            .HasColumnType("geometry(Polygon,4326)")
            .HasColumnName("limite");
        entity.Property(e => e.Nombre)
            .HasMaxLength(80)
            .HasColumnName("nombre");
        entity.Property(e => e.Numero).HasColumnName("numero");
    }
}
