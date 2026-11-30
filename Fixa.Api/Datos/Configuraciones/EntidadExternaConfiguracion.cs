using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class EntidadExternaConfiguracion : IEntityTypeConfiguration<EntidadExterna>
{
    public void Configure(EntityTypeBuilder<EntidadExterna> entity)
    {
        entity.HasKey(e => e.Id).HasName("entidades_externas_pkey");

        entity.ToTable("entidades_externas");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.Contacto)
            .HasMaxLength(120)
            .HasColumnName("contacto");
        entity.Property(e => e.Nombre)
            .HasMaxLength(120)
            .HasColumnName("nombre");
    }
}
