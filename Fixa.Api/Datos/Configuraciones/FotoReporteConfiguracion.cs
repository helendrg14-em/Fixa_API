using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class FotoReporteConfiguracion : IEntityTypeConfiguration<FotoReporte>
{
    public void Configure(EntityTypeBuilder<FotoReporte> entity)
    {
        entity.HasKey(e => e.Id).HasName("fotos_reporte_pkey");

        entity.ToTable("fotos_reporte");

        entity.HasIndex(e => e.ReporteId, "fotos_reporte_reporte_id_index");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.FechaCarga)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("fecha_carga");
        entity.Property(e => e.PublicId)
            .HasMaxLength(200)
            .HasColumnName("public_id");
        entity.Property(e => e.ReporteId).HasColumnName("reporte_id");
        entity.Property(e => e.Url)
            .HasMaxLength(500)
            .HasColumnName("url");

        entity.HasOne(d => d.Reporte).WithMany(p => p.FotosReporte)
            .HasForeignKey(d => d.ReporteId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fotos_reporte_reporte_id_foreign");
    }
}
