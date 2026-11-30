using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class UnidadResponsableConfiguracion : IEntityTypeConfiguration<UnidadResponsable>
{
    public void Configure(EntityTypeBuilder<UnidadResponsable> entity)
    {
        entity.HasKey(e => e.Id).HasName("unidades_responsables_pkey");

        entity.ToTable("unidades_responsables");

        entity.HasIndex(e => e.Sigla, "unidades_responsables_sigla_unique").IsUnique();

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.Nombre)
            .HasMaxLength(120)
            .HasColumnName("nombre");
        entity.Property(e => e.Sigla)
            .HasMaxLength(20)
            .HasColumnName("sigla");
    }
}
