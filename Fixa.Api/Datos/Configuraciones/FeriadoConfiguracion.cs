using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class FeriadoConfiguracion : IEntityTypeConfiguration<Feriado>
{
    public void Configure(EntityTypeBuilder<Feriado> entity)
    {
        entity.HasKey(e => e.Id).HasName("feriados_pkey");

        entity.ToTable("feriados");

        entity.HasIndex(e => e.Fecha, "feriados_fecha_unique").IsUnique();

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.Fecha).HasColumnName("fecha");
        entity.Property(e => e.Fuente)
            .HasMaxLength(200)
            .HasColumnName("fuente");
        entity.Property(e => e.Nombre)
            .HasMaxLength(100)
            .HasColumnName("nombre");
    }
}
