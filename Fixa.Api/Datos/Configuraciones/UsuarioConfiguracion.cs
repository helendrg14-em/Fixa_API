using Fixa.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fixa.Api.Datos.Configuraciones;

public sealed class UsuarioConfiguracion : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> entity)
    {
        entity.HasKey(e => e.Id).HasName("usuarios_pkey");

        entity.ToTable("usuarios");

        entity.HasIndex(e => e.Correo, "usuarios_correo_unique").IsUnique();

        entity.HasIndex(e => e.CuadrillaId, "usuarios_cuadrilla_id_index");

        entity.HasIndex(e => e.DistritoId, "usuarios_distrito_id_index");

        entity.HasIndex(e => e.UnidadId, "usuarios_unidad_id_index");

        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.Activo)
            .HasDefaultValue(true)
            .HasColumnName("activo");
        entity.Property(e => e.Apellidos)
            .HasMaxLength(80)
            .HasColumnName("apellidos");
        entity.Property(e => e.Cargo)
            .HasMaxLength(80)
            .HasColumnName("cargo");
        entity.Property(e => e.Codigo2faExpira)
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("codigo_2fa_expira");
        entity.Property(e => e.Codigo2faHash)
            .HasMaxLength(255)
            .HasColumnName("codigo_2fa_hash");
        entity.Property(e => e.Correo)
            .HasMaxLength(120)
            .HasColumnName("correo");
        entity.Property(e => e.CuadrillaId).HasColumnName("cuadrilla_id");
        entity.Property(e => e.DebeRegistrarPassword)
            .HasDefaultValue(true)
            .HasColumnName("debe_registrar_password");
        entity.Property(e => e.DistritoId).HasColumnName("distrito_id");
        entity.Property(e => e.Especialidad)
            .HasMaxLength(80)
            .HasColumnName("especialidad");
        entity.Property(e => e.FechaCreacion)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("fecha_creacion");
        entity.Property(e => e.Nombres)
            .HasMaxLength(80)
            .HasColumnName("nombres");
        entity.Property(e => e.PasswordHash)
            .HasMaxLength(255)
            .HasColumnName("password_hash");
        entity.Property(e => e.PuntoAtencion)
            .HasMaxLength(80)
            .HasColumnName("punto_atencion");
        entity.Property(e => e.Requiere2fa).HasColumnName("requiere_2fa");
        entity.Property(e => e.Rol)
            .HasMaxLength(20)
            .HasColumnName("rol");
        entity.Property(e => e.TokenExpira)
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("token_expira");
        entity.Property(e => e.TokenRecuperacionHash)
            .HasMaxLength(255)
            .HasColumnName("token_recuperacion_hash");
        entity.Property(e => e.UltimoAcceso)
            .HasColumnType("timestamp(0) without time zone")
            .HasColumnName("ultimo_acceso");
        entity.Property(e => e.UnidadId).HasColumnName("unidad_id");

        entity.HasOne(d => d.Cuadrilla).WithMany(p => p.Usuarios)
            .HasForeignKey(d => d.CuadrillaId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("usuarios_cuadrilla_id_foreign");

        entity.HasOne(d => d.Distrito).WithMany(p => p.Usuarios)
            .HasForeignKey(d => d.DistritoId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("usuarios_distrito_id_foreign");

        entity.HasOne(d => d.Unidad).WithMany(p => p.Usuarios)
            .HasForeignKey(d => d.UnidadId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("usuarios_unidad_id_foreign");
    }
}
