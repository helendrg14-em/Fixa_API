using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class ReporteConfiguracion : IEntityTypeConfiguration<Reporte>
{
    public void Configure(EntityTypeBuilder<Reporte> entity)
    {
        entity.HasKey(e => e.Id).HasName("reportes_pkey");

        entity.ToTable("reportes");

        entity.HasIndex(e => e.CasoId, "reportes_caso_id_index");

        entity.HasIndex(e => e.ClaveIdempotencia, "reportes_clave_idempotencia_unique").IsUnique();

        entity.HasIndex(e => e.Codigo, "reportes_codigo_unique").IsUnique();

        entity.HasIndex(e => e.DistritoId, "reportes_distrito_id_index");

        entity.HasIndex(e => e.OperadorId, "reportes_operador_id_index");

        entity.HasIndex(e => e.Ubicacion, "reportes_ubicacion_spatialindex").HasMethod("gist");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.CanalOrigen)
            .HasMaxLength(25)
            .HasColumnName("canal_origen");
        entity.Property(e => e.CasoId).HasColumnName("caso_id");
        entity.Property(e => e.ClaveHash)
            .HasMaxLength(255)
            .HasColumnName("clave_hash");
        entity.Property(e => e.ClaveIdempotencia)
            .HasMaxLength(64)
            .HasColumnName("clave_idempotencia");
        entity.Property(e => e.Codigo)
            .HasMaxLength(20)
            .HasColumnName("codigo");
        entity.Property(e => e.CodigoAvisoCobranza)
            .HasMaxLength(30)
            .HasColumnName("codigo_aviso_cobranza");
        entity.Property(e => e.Conformidad).HasColumnName("conformidad");
        entity.Property(e => e.CorreoContacto)
            .HasMaxLength(120)
            .HasColumnName("correo_contacto");
        entity.Property(e => e.Descripcion).HasColumnName("descripcion");
        entity.Property(e => e.Direccion)
            .HasMaxLength(200)
            .HasColumnName("direccion");
        entity.Property(e => e.DistritoId).HasColumnName("distrito_id");
        entity.Property(e => e.EsApoyo).HasColumnName("es_apoyo");
        entity.Property(e => e.FechaConformidad)
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("fecha_conformidad");
        entity.Property(e => e.FechaRegistro)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("fecha_registro");
        entity.Property(e => e.MotivoSinFoto)
            .HasMaxLength(200)
            .HasColumnName("motivo_sin_foto");
        entity.Property(e => e.NumeroLuminarias).HasColumnName("numero_luminarias");
        entity.Property(e => e.OperadorId).HasColumnName("operador_id");
        entity.Property(e => e.Referencia)
            .HasMaxLength(200)
            .HasColumnName("referencia");
        entity.Property(e => e.TipoIncidencia)
            .HasMaxLength(30)
            .HasColumnName("tipo_incidencia");
        entity.Property(e => e.TokenDispositivo)
            .HasMaxLength(255)
            .HasColumnName("token_dispositivo");
        entity.Property(e => e.Ubicacion)
            .HasColumnType("geometry(Point,4326)")
            .HasColumnName("ubicacion");

        entity.Property(e => e.EliminadoEn)
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("eliminado_en");

        entity.HasQueryFilter(e => e.EliminadoEn == null);

        entity.HasOne(d => d.Caso).WithMany(p => p.Reportes)
            .HasForeignKey(d => d.CasoId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("reportes_caso_id_foreign");

        entity.HasOne(d => d.Distrito).WithMany(p => p.Reportes)
            .HasForeignKey(d => d.DistritoId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("reportes_distrito_id_foreign");

        entity.HasOne(d => d.Operador).WithMany(p => p.Reportes)
            .HasForeignKey(d => d.OperadorId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("reportes_operador_id_foreign");
    }
}
