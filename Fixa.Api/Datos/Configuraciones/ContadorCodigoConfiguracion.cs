using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class ContadorCodigoConfiguracion : IEntityTypeConfiguration<ContadorCodigo>
{
    public void Configure(EntityTypeBuilder<ContadorCodigo> entity)
    {
        entity.HasKey(e => e.Anio).HasName("contadores_codigo_pkey");

        entity.ToTable("contadores_codigo");

        entity.Property(e => e.Anio)
            .ValueGeneratedNever()
            .HasColumnName("anio");
        entity.Property(e => e.Ultimo).HasColumnName("ultimo");
    }
}
