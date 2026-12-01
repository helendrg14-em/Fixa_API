using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class CasoConfiguracion : IEntityTypeConfiguration<Caso>
{
    public void Configure(EntityTypeBuilder<Caso> entity)
    {
        entity.HasKey(e => e.Id).HasName("casos_pkey");

        entity.ToTable("casos");

        entity.HasIndex(e => e.CategoriaId, "casos_categoria_id_index");

        entity.HasIndex(e => e.Estado, "casos_estado_index");

        entity.HasIndex(e => e.UnidadId, "casos_unidad_id_index");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.CategoriaId).HasColumnName("categoria_id");
        entity.Property(e => e.Estado)
            .HasMaxLength(25)
            .HasColumnName("estado");
        entity.Property(e => e.FechaCierre)
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("fecha_cierre");
        entity.Property(e => e.FechaCreacion)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("fecha_creacion");
        entity.Property(e => e.FechaObjetivo)
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("fecha_objetivo");
        entity.Property(e => e.JustificacionPrioridad).HasColumnName("justificacion_prioridad");
        entity.Property(e => e.Prioridad)
            .HasMaxLength(10)
            .HasColumnName("prioridad");
        entity.Property(e => e.RequiereVerificacionCampo).HasColumnName("requiere_verificacion_campo");
        entity.Property(e => e.UnidadId).HasColumnName("unidad_id");
        entity.Property(e => e.Vencido).HasColumnName("vencido");

        entity.Property(e => e.EliminadoEn)
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("eliminado_en");

        entity.HasQueryFilter(e => e.EliminadoEn == null);

        entity.HasOne(d => d.Categoria).WithMany(p => p.Casos)
            .HasForeignKey(d => d.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("casos_categoria_id_foreign");

        entity.HasOne(d => d.Unidad).WithMany(p => p.Casos)
            .HasForeignKey(d => d.UnidadId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("casos_unidad_id_foreign");
    }
}
