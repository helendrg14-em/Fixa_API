using System;
using Fixa.Api.Datos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NetTopologySuite.Geometries;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Fixa.Api.Datos.Migraciones
{
    [DbContext(typeof(FixaDbContext))]
    [Migration("20261127120450_PlantillasDeNotificacion")]
    partial class PlantillasDeNotificacion
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.14")
                .HasAnnotation("Relational:MaxIdentifierLength", 63);

            NpgsqlModelBuilderExtensions.HasPostgresExtension(modelBuilder, "fuzzystrmatch");
            NpgsqlModelBuilderExtensions.HasPostgresExtension(modelBuilder, "postgis");
            NpgsqlModelBuilderExtensions.HasPostgresExtension(modelBuilder, "tiger", "postgis_tiger_geocoder");
            NpgsqlModelBuilderExtensions.HasPostgresExtension(modelBuilder, "topology", "postgis_topology");
            NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Caso", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<long>("CategoriaId")
                        .HasColumnType("bigint")
                        .HasColumnName("categoria_id");

                    b.Property<string>("Estado")
                        .IsRequired()
                        .HasMaxLength(25)
                        .HasColumnType("character varying(25)")
                        .HasColumnName("estado");

                    b.Property<DateTime?>("FechaCierre")
                        .HasColumnType("timestamp(0) without time zone")
                        .HasColumnName("fecha_cierre");

                    b.Property<DateTime>("FechaCreacion")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp(0) without time zone")
                        .HasColumnName("fecha_creacion")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<DateTime?>("FechaObjetivo")
                        .HasColumnType("timestamp(0) without time zone")
                        .HasColumnName("fecha_objetivo");

                    b.Property<string>("JustificacionPrioridad")
                        .HasColumnType("text")
                        .HasColumnName("justificacion_prioridad");

                    b.Property<string>("Prioridad")
                        .HasMaxLength(10)
                        .HasColumnType("character varying(10)")
                        .HasColumnName("prioridad");

                    b.Property<bool>("RequiereVerificacionCampo")
                        .HasColumnType("boolean")
                        .HasColumnName("requiere_verificacion_campo");

                    b.Property<long?>("UnidadId")
                        .HasColumnType("bigint")
                        .HasColumnName("unidad_id");

                    b.Property<bool>("Vencido")
                        .HasColumnType("boolean")
                        .HasColumnName("vencido");

                    b.HasKey("Id")
                        .HasName("casos_pkey");

                    b.HasIndex(new[] { "CategoriaId" }, "casos_categoria_id_index");

                    b.HasIndex(new[] { "Estado" }, "casos_estado_index");

                    b.HasIndex(new[] { "UnidadId" }, "casos_unidad_id_index");

                    b.ToTable("casos", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Categoria", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<bool>("Activa")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("boolean")
                        .HasDefaultValue(true)
                        .HasColumnName("activa");

                    b.Property<string>("Codigo")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("character varying(20)")
                        .HasColumnName("codigo");

                    b.Property<string>("Descripcion")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("descripcion");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(60)
                        .HasColumnType("character varying(60)")
                        .HasColumnName("nombre");

                    b.Property<int>("RadioCercaniaM")
                        .HasColumnType("integer")
                        .HasColumnName("radio_cercania_m");

                    b.Property<long>("UnidadId")
                        .HasColumnType("bigint")
                        .HasColumnName("unidad_id");

                    b.HasKey("Id")
                        .HasName("categorias_pkey");

                    b.HasIndex(new[] { "Codigo" }, "categorias_codigo_unique")
                        .IsUnique();

                    b.HasIndex(new[] { "Nombre" }, "categorias_nombre_unique")
                        .IsUnique();

                    b.HasIndex(new[] { "UnidadId" }, "categorias_unidad_id_index");

                    b.ToTable("categorias", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.ContadorCodigo", b =>
                {
                    b.Property<int>("Anio")
                        .HasColumnType("integer")
                        .HasColumnName("anio");

                    b.Property<int>("Ultimo")
                        .HasColumnType("integer")
                        .HasColumnName("ultimo");

                    b.HasKey("Anio")
                        .HasName("contadores_codigo_pkey");

                    b.ToTable("contadores_codigo", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Cuadrilla", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(60)
                        .HasColumnType("character varying(60)")
                        .HasColumnName("nombre");

                    b.Property<string>("Turno")
                        .IsRequired()
                        .HasMaxLength(10)
                        .HasColumnType("character varying(10)")
                        .HasColumnName("turno");

                    b.Property<long>("UnidadId")
                        .HasColumnType("bigint")
                        .HasColumnName("unidad_id");

                    b.HasKey("Id")
                        .HasName("cuadrillas_pkey");

                    b.HasIndex(new[] { "UnidadId" }, "cuadrillas_unidad_id_index");

                    b.ToTable("cuadrillas", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Derivacion", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<long>("CasoId")
                        .HasColumnType("bigint")
                        .HasColumnName("caso_id");

                    b.Property<long>("EntidadId")
                        .HasColumnType("bigint")
                        .HasColumnName("entidad_id");

                    b.Property<string>("EstadoSeguimiento")
                        .IsRequired()
                        .HasMaxLength(25)
                        .HasColumnType("character varying(25)")
                        .HasColumnName("estado_seguimiento");

                    b.Property<DateTime>("FechaDerivacion")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp(0) without time zone")
                        .HasColumnName("fecha_derivacion")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<DateTime?>("FechaRespuesta")
                        .HasColumnType("timestamp(0) without time zone")
                        .HasColumnName("fecha_respuesta");

                    b.Property<string>("Motivo")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("motivo");

                    b.Property<long>("ResponsableId")
                        .HasColumnType("bigint")
                        .HasColumnName("responsable_id");

                    b.Property<string>("RespuestaEntidad")
                        .HasColumnType("text")
                        .HasColumnName("respuesta_entidad");

                    b.HasKey("Id")
                        .HasName("derivaciones_pkey");

                    b.HasIndex(new[] { "CasoId" }, "derivaciones_caso_id_index");

                    b.HasIndex(new[] { "EntidadId" }, "derivaciones_entidad_id_index");

                    b.HasIndex(new[] { "ResponsableId" }, "derivaciones_responsable_id_index");

                    b.ToTable("derivaciones", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Distrito", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<Polygon>("Limite")
                        .IsRequired()
                        .HasColumnType("geometry(Polygon,4326)")
                        .HasColumnName("limite");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(80)
                        .HasColumnType("character varying(80)")
                        .HasColumnName("nombre");

                    b.Property<int>("Numero")
                        .HasColumnType("integer")
                        .HasColumnName("numero");

                    b.HasKey("Id")
                        .HasName("distritos_pkey");

                    b.HasIndex(new[] { "Limite" }, "distritos_limite_spatialindex");

                    NpgsqlIndexBuilderExtensions.HasMethod(b.HasIndex(new[] { "Limite" }, "distritos_limite_spatialindex"), "gist");

                    b.HasIndex(new[] { "Numero" }, "distritos_numero_unique")
                        .IsUnique();

                    b.ToTable("distritos", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.EntidadExterna", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<string>("Contacto")
                        .HasMaxLength(120)
                        .HasColumnType("character varying(120)")
                        .HasColumnName("contacto");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("character varying(120)")
                        .HasColumnName("nombre");

                    b.HasKey("Id")
                        .HasName("entidades_externas_pkey");

                    b.ToTable("entidades_externas", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.EventoHistorial", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<long>("CasoId")
                        .HasColumnType("bigint")
                        .HasColumnName("caso_id");

                    b.Property<string>("Detalle")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("detalle");

                    b.Property<string>("EstadoAnterior")
                        .HasMaxLength(25)
                        .HasColumnType("character varying(25)")
                        .HasColumnName("estado_anterior");

                    b.Property<string>("EstadoNuevo")
                        .HasMaxLength(25)
                        .HasColumnType("character varying(25)")
                        .HasColumnName("estado_nuevo");

                    b.Property<DateTime>("FechaHora")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp(0) without time zone")
                        .HasColumnName("fecha_hora")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<string>("Motivo")
                        .HasColumnType("text")
                        .HasColumnName("motivo");

                    b.Property<string>("Tipo")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("character varying(20)")
                        .HasColumnName("tipo");

                    b.Property<long?>("UsuarioId")
                        .HasColumnType("bigint")
                        .HasColumnName("usuario_id");

                    b.HasKey("Id")
                        .HasName("eventos_historial_pkey");

                    b.HasIndex(new[] { "CasoId" }, "eventos_historial_caso_id_index");

                    b.HasIndex(new[] { "UsuarioId" }, "eventos_historial_usuario_id_index");

                    b.ToTable("eventos_historial", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Evidencia", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<string>("Descripcion")
                        .HasMaxLength(200)
                        .HasColumnType("character varying(200)")
                        .HasColumnName("descripcion");

                    b.Property<long>("IntervencionId")
                        .HasColumnType("bigint")
                        .HasColumnName("intervencion_id");

                    b.Property<string>("Tipo")
                        .IsRequired()
                        .HasMaxLength(15)
                        .HasColumnType("character varying(15)")
                        .HasColumnName("tipo");

                    b.Property<string>("Url")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("character varying(500)")
                        .HasColumnName("url");

                    b.HasKey("Id")
                        .HasName("evidencias_pkey");

                    b.HasIndex(new[] { "IntervencionId" }, "evidencias_intervencion_id_index");

                    b.ToTable("evidencias", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Feriado", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<DateOnly>("Fecha")
                        .HasColumnType("date")
                        .HasColumnName("fecha");

                    b.Property<string>("Fuente")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("character varying(200)")
                        .HasColumnName("fuente");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("character varying(100)")
                        .HasColumnName("nombre");

                    b.HasKey("Id")
                        .HasName("feriados_pkey");

                    b.HasIndex(new[] { "Fecha" }, "feriados_fecha_unique")
                        .IsUnique();

                    b.ToTable("feriados", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.FotoReporte", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<DateTime>("FechaCarga")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp(0) without time zone")
                        .HasColumnName("fecha_carga")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<string>("PublicId")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("character varying(200)")
                        .HasColumnName("public_id");

                    b.Property<long>("ReporteId")
                        .HasColumnType("bigint")
                        .HasColumnName("reporte_id");

                    b.Property<string>("Url")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("character varying(500)")
                        .HasColumnName("url");

                    b.HasKey("Id")
                        .HasName("fotos_reporte_pkey");

                    b.HasIndex(new[] { "ReporteId" }, "fotos_reporte_reporte_id_index");

                    b.ToTable("fotos_reporte", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Intervencion", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<long>("CasoId")
                        .HasColumnType("bigint")
                        .HasColumnName("caso_id");

                    b.Property<string>("EstadoValidacion")
                        .IsRequired()
                        .HasMaxLength(15)
                        .HasColumnType("character varying(15)")
                        .HasColumnName("estado_validacion");

                    b.Property<DateTime>("Fecha")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp(0) without time zone")
                        .HasColumnName("fecha")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<string>("ObservacionValidacion")
                        .HasColumnType("text")
                        .HasColumnName("observacion_validacion");

                    b.Property<long?>("SupervisorId")
                        .HasColumnType("bigint")
                        .HasColumnName("supervisor_id");

                    b.Property<long>("TecnicoId")
                        .HasColumnType("bigint")
                        .HasColumnName("tecnico_id");

                    b.Property<string>("TrabajoRealizado")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("trabajo_realizado");

                    b.HasKey("Id")
                        .HasName("intervenciones_pkey");

                    b.HasIndex(new[] { "CasoId" }, "intervenciones_caso_id_index");

                    b.HasIndex(new[] { "SupervisorId" }, "intervenciones_supervisor_id_index");

                    b.HasIndex(new[] { "TecnicoId" }, "intervenciones_tecnico_id_index");

                    b.ToTable("intervenciones", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.MetaAtencion", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<long>("CategoriaId")
                        .HasColumnType("bigint")
                        .HasColumnName("categoria_id");

                    b.Property<int?>("PlazoDiasHabiles")
                        .HasColumnType("integer")
                        .HasColumnName("plazo_dias_habiles");

                    b.Property<int?>("PlazoHoras")
                        .HasColumnType("integer")
                        .HasColumnName("plazo_horas");

                    b.Property<string>("Prioridad")
                        .IsRequired()
                        .HasMaxLength(10)
                        .HasColumnType("character varying(10)")
                        .HasColumnName("prioridad");

                    b.Property<DateOnly>("VigenteDesde")
                        .HasColumnType("date")
                        .HasColumnName("vigente_desde");

                    b.Property<DateOnly?>("VigenteHasta")
                        .HasColumnType("date")
                        .HasColumnName("vigente_hasta");

                    b.HasKey("Id")
                        .HasName("metas_atencion_pkey");

                    b.HasIndex(new[] { "CategoriaId" }, "metas_atencion_categoria_id_index");

                    b.ToTable("metas_atencion", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Notificacion", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<string>("Canal")
                        .IsRequired()
                        .HasMaxLength(10)
                        .HasColumnType("character varying(10)")
                        .HasColumnName("canal");

                    b.Property<string>("Destino")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("destino");

                    b.Property<string>("EstadoEntrega")
                        .IsRequired()
                        .HasMaxLength(15)
                        .HasColumnType("character varying(15)")
                        .HasColumnName("estado_entrega");

                    b.Property<long>("EventoId")
                        .HasColumnType("bigint")
                        .HasColumnName("evento_id");

                    b.Property<DateTime?>("FechaEnvio")
                        .HasColumnType("timestamp(0) without time zone")
                        .HasColumnName("fecha_envio");

                    b.Property<long>("ReporteId")
                        .HasColumnType("bigint")
                        .HasColumnName("reporte_id");

                    b.HasKey("Id")
                        .HasName("notificaciones_pkey");

                    b.HasIndex(new[] { "EventoId" }, "notificaciones_evento_id_index");

                    b.HasIndex(new[] { "ReporteId" }, "notificaciones_reporte_id_index");

                    b.ToTable("notificaciones", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.PlantillaNotificacion", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<bool>("Activa")
                        .HasColumnType("boolean")
                        .HasColumnName("activa");

                    b.Property<string>("Cuerpo")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("character varying(500)")
                        .HasColumnName("cuerpo");

                    b.Property<string>("Estado")
                        .IsRequired()
                        .HasMaxLength(25)
                        .HasColumnType("character varying(25)")
                        .HasColumnName("estado");

                    b.Property<DateTime>("FechaActualizacion")
                        .HasColumnType("timestamp(0) without time zone")
                        .HasColumnName("fecha_actualizacion");

                    b.Property<string>("Titulo")
                        .IsRequired()
                        .HasMaxLength(80)
                        .HasColumnType("character varying(80)")
                        .HasColumnName("titulo");

                    b.HasKey("Id")
                        .HasName("plantillas_notificacion_pkey");

                    b.HasIndex(new[] { "Estado" }, "plantillas_notificacion_estado_unique")
                        .IsUnique();

                    b.ToTable("plantillas_notificacion", (string)null);

                    b.HasData(
                        new
                        {
                            Id = 1L,
                            Activa = true,
                            Cuerpo = "Recibimos tu reporte {codigo}. Te avisaremos cuando avance.",
                            Estado = "recibida",
                            FechaActualizacion = new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified),
                            Titulo = "FIXA: tu reporte cambió de estado"
                        },
                        new
                        {
                            Id = 2L,
                            Activa = true,
                            Cuerpo = "Tu reporte {codigo} está en revisión por la unidad responsable.",
                            Estado = "en_revision",
                            FechaActualizacion = new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified),
                            Titulo = "FIXA: tu reporte cambió de estado"
                        },
                        new
                        {
                            Id = 3L,
                            Activa = true,
                            Cuerpo = "Tu reporte {codigo} fue asignado a la unidad que lo atenderá.",
                            Estado = "asignada",
                            FechaActualizacion = new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified),
                            Titulo = "FIXA: tu reporte cambió de estado"
                        },
                        new
                        {
                            Id = 4L,
                            Activa = true,
                            Cuerpo = "Tu reporte {codigo} ya tiene una cuadrilla y una fecha de atención.",
                            Estado = "programada",
                            FechaActualizacion = new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified),
                            Titulo = "FIXA: tu reporte cambió de estado"
                        },
                        new
                        {
                            Id = 5L,
                            Activa = true,
                            Cuerpo = "Una cuadrilla está atendiendo tu reporte {codigo}.",
                            Estado = "en_atencion",
                            FechaActualizacion = new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified),
                            Titulo = "FIXA: tu reporte cambió de estado"
                        },
                        new
                        {
                            Id = 6L,
                            Activa = true,
                            Cuerpo = "El trabajo de tu reporte {codigo} se está verificando.",
                            Estado = "pendiente_validacion",
                            FechaActualizacion = new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified),
                            Titulo = "FIXA: tu reporte cambió de estado"
                        },
                        new
                        {
                            Id = 7L,
                            Activa = true,
                            Cuerpo = "Tu reporte {codigo} fue atendido. Confirma en la app si quedaste conforme.",
                            Estado = "cerrada",
                            FechaActualizacion = new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified),
                            Titulo = "FIXA: tu reporte cambió de estado"
                        },
                        new
                        {
                            Id = 8L,
                            Activa = true,
                            Cuerpo = "Tu reporte {codigo} no pudo ser atendido. Revisa el motivo en la app.",
                            Estado = "rechazada",
                            FechaActualizacion = new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified),
                            Titulo = "FIXA: tu reporte cambió de estado"
                        },
                        new
                        {
                            Id = 9L,
                            Activa = true,
                            Cuerpo = "Tu reporte {codigo} se unió a otro caso del mismo problema.",
                            Estado = "duplicada",
                            FechaActualizacion = new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified),
                            Titulo = "FIXA: tu reporte cambió de estado"
                        },
                        new
                        {
                            Id = 10L,
                            Activa = true,
                            Cuerpo = "Tu reporte {codigo} fue derivado a la entidad que corresponde.",
                            Estado = "derivada",
                            FechaActualizacion = new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified),
                            Titulo = "FIXA: tu reporte cambió de estado"
                        });
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Programacion", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<long>("CasoId")
                        .HasColumnType("bigint")
                        .HasColumnName("caso_id");

                    b.Property<long>("CuadrillaId")
                        .HasColumnType("bigint")
                        .HasColumnName("cuadrilla_id");

                    b.Property<DateOnly>("FechaPrevista")
                        .HasColumnType("date")
                        .HasColumnName("fecha_prevista");

                    b.Property<string>("MotivoReprogramacion")
                        .HasMaxLength(200)
                        .HasColumnType("character varying(200)")
                        .HasColumnName("motivo_reprogramacion");

                    b.Property<bool>("Vigente")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("boolean")
                        .HasDefaultValue(true)
                        .HasColumnName("vigente");

                    b.HasKey("Id")
                        .HasName("programaciones_pkey");

                    b.HasIndex(new[] { "CasoId" }, "programaciones_caso_id_index");

                    b.HasIndex(new[] { "CuadrillaId" }, "programaciones_cuadrilla_id_index");

                    b.ToTable("programaciones", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Reporte", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<string>("CanalOrigen")
                        .IsRequired()
                        .HasMaxLength(25)
                        .HasColumnType("character varying(25)")
                        .HasColumnName("canal_origen");

                    b.Property<long>("CasoId")
                        .HasColumnType("bigint")
                        .HasColumnName("caso_id");

                    b.Property<string>("ClaveHash")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("clave_hash");

                    b.Property<string>("ClaveIdempotencia")
                        .IsRequired()
                        .HasMaxLength(64)
                        .HasColumnType("character varying(64)")
                        .HasColumnName("clave_idempotencia");

                    b.Property<string>("Codigo")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("character varying(20)")
                        .HasColumnName("codigo");

                    b.Property<string>("CodigoAvisoCobranza")
                        .HasMaxLength(30)
                        .HasColumnType("character varying(30)")
                        .HasColumnName("codigo_aviso_cobranza");

                    b.Property<bool?>("Conformidad")
                        .HasColumnType("boolean")
                        .HasColumnName("conformidad");

                    b.Property<string>("CorreoContacto")
                        .HasMaxLength(120)
                        .HasColumnType("character varying(120)")
                        .HasColumnName("correo_contacto");

                    b.Property<string>("Descripcion")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("descripcion");

                    b.Property<string>("Direccion")
                        .HasMaxLength(200)
                        .HasColumnType("character varying(200)")
                        .HasColumnName("direccion");

                    b.Property<long>("DistritoId")
                        .HasColumnType("bigint")
                        .HasColumnName("distrito_id");

                    b.Property<bool>("EsApoyo")
                        .HasColumnType("boolean")
                        .HasColumnName("es_apoyo");

                    b.Property<DateTime?>("FechaConformidad")
                        .HasColumnType("timestamp(0) without time zone")
                        .HasColumnName("fecha_conformidad");

                    b.Property<DateTime>("FechaRegistro")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp(0) without time zone")
                        .HasColumnName("fecha_registro")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<string>("MotivoSinFoto")
                        .HasMaxLength(200)
                        .HasColumnType("character varying(200)")
                        .HasColumnName("motivo_sin_foto");

                    b.Property<int?>("NumeroLuminarias")
                        .HasColumnType("integer")
                        .HasColumnName("numero_luminarias");

                    b.Property<long?>("OperadorId")
                        .HasColumnType("bigint")
                        .HasColumnName("operador_id");

                    b.Property<string>("Referencia")
                        .HasMaxLength(200)
                        .HasColumnType("character varying(200)")
                        .HasColumnName("referencia");

                    b.Property<string>("TipoIncidencia")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("character varying(30)")
                        .HasColumnName("tipo_incidencia");

                    b.Property<string>("TokenDispositivo")
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("token_dispositivo");

                    b.Property<Point>("Ubicacion")
                        .IsRequired()
                        .HasColumnType("geometry(Point,4326)")
                        .HasColumnName("ubicacion");

                    b.HasKey("Id")
                        .HasName("reportes_pkey");

                    b.HasIndex(new[] { "CasoId" }, "reportes_caso_id_index");

                    b.HasIndex(new[] { "ClaveIdempotencia" }, "reportes_clave_idempotencia_unique")
                        .IsUnique();

                    b.HasIndex(new[] { "Codigo" }, "reportes_codigo_unique")
                        .IsUnique();

                    b.HasIndex(new[] { "DistritoId" }, "reportes_distrito_id_index");

                    b.HasIndex(new[] { "OperadorId" }, "reportes_operador_id_index");

                    b.HasIndex(new[] { "Ubicacion" }, "reportes_ubicacion_spatialindex");

                    NpgsqlIndexBuilderExtensions.HasMethod(b.HasIndex(new[] { "Ubicacion" }, "reportes_ubicacion_spatialindex"), "gist");

                    b.ToTable("reportes", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.SolicitudRevision", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<string>("Estado")
                        .IsRequired()
                        .HasMaxLength(15)
                        .HasColumnType("character varying(15)")
                        .HasColumnName("estado");

                    b.Property<DateTime?>("FechaResolucion")
                        .HasColumnType("timestamp(0) without time zone")
                        .HasColumnName("fecha_resolucion");

                    b.Property<DateTime>("FechaSolicitud")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp(0) without time zone")
                        .HasColumnName("fecha_solicitud")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<string>("Motivo")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("motivo");

                    b.Property<long>("ReporteId")
                        .HasColumnType("bigint")
                        .HasColumnName("reporte_id");

                    b.Property<string>("Respuesta")
                        .HasColumnType("text")
                        .HasColumnName("respuesta");

                    b.Property<long?>("SupervisorId")
                        .HasColumnType("bigint")
                        .HasColumnName("supervisor_id");

                    b.HasKey("Id")
                        .HasName("solicitudes_revision_pkey");

                    b.HasIndex(new[] { "ReporteId" }, "solicitudes_revision_reporte_id_index");

                    b.HasIndex(new[] { "SupervisorId" }, "solicitudes_revision_supervisor_id_index");

                    b.ToTable("solicitudes_revision", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.UnidadResponsable", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("character varying(120)")
                        .HasColumnName("nombre");

                    b.Property<string>("Sigla")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("character varying(20)")
                        .HasColumnName("sigla");

                    b.HasKey("Id")
                        .HasName("unidades_responsables_pkey");

                    b.HasIndex(new[] { "Sigla" }, "unidades_responsables_sigla_unique")
                        .IsUnique();

                    b.ToTable("unidades_responsables", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Usuario", b =>
                {
                    b.Property<long>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("Id"));

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("boolean")
                        .HasDefaultValue(true)
                        .HasColumnName("activo");

                    b.Property<string>("Apellidos")
                        .IsRequired()
                        .HasMaxLength(80)
                        .HasColumnType("character varying(80)")
                        .HasColumnName("apellidos");

                    b.Property<string>("Cargo")
                        .HasMaxLength(80)
                        .HasColumnType("character varying(80)")
                        .HasColumnName("cargo");

                    b.Property<DateTime?>("Codigo2faExpira")
                        .HasColumnType("timestamp(0) without time zone")
                        .HasColumnName("codigo_2fa_expira");

                    b.Property<string>("Codigo2faHash")
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("codigo_2fa_hash");

                    b.Property<string>("Correo")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("character varying(120)")
                        .HasColumnName("correo");

                    b.Property<long?>("CuadrillaId")
                        .HasColumnType("bigint")
                        .HasColumnName("cuadrilla_id");

                    b.Property<bool>("DebeRegistrarPassword")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("boolean")
                        .HasDefaultValue(true)
                        .HasColumnName("debe_registrar_password");

                    b.Property<long?>("DistritoId")
                        .HasColumnType("bigint")
                        .HasColumnName("distrito_id");

                    b.Property<string>("Especialidad")
                        .HasMaxLength(80)
                        .HasColumnType("character varying(80)")
                        .HasColumnName("especialidad");

                    b.Property<DateTime>("FechaCreacion")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp(0) without time zone")
                        .HasColumnName("fecha_creacion")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<string>("Nombres")
                        .IsRequired()
                        .HasMaxLength(80)
                        .HasColumnType("character varying(80)")
                        .HasColumnName("nombres");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("password_hash");

                    b.Property<string>("PuntoAtencion")
                        .HasMaxLength(80)
                        .HasColumnType("character varying(80)")
                        .HasColumnName("punto_atencion");

                    b.Property<bool>("Requiere2fa")
                        .HasColumnType("boolean")
                        .HasColumnName("requiere_2fa");

                    b.Property<string>("Rol")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("character varying(20)")
                        .HasColumnName("rol");

                    b.Property<DateTime?>("TokenExpira")
                        .HasColumnType("timestamp(0) without time zone")
                        .HasColumnName("token_expira");

                    b.Property<string>("TokenRecuperacionHash")
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("token_recuperacion_hash");

                    b.Property<DateTime?>("UltimoAcceso")
                        .HasColumnType("timestamp(0) without time zone")
                        .HasColumnName("ultimo_acceso");

                    b.Property<long?>("UnidadId")
                        .HasColumnType("bigint")
                        .HasColumnName("unidad_id");

                    b.HasKey("Id")
                        .HasName("usuarios_pkey");

                    b.HasIndex(new[] { "Correo" }, "usuarios_correo_unique")
                        .IsUnique();

                    b.HasIndex(new[] { "CuadrillaId" }, "usuarios_cuadrilla_id_index");

                    b.HasIndex(new[] { "DistritoId" }, "usuarios_distrito_id_index");

                    b.HasIndex(new[] { "UnidadId" }, "usuarios_unidad_id_index");

                    b.ToTable("usuarios", (string)null);
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Caso", b =>
                {
                    b.HasOne("Fixa.Api.Modelos.Entidades.Categoria", "Categoria")
                        .WithMany("Casos")
                        .HasForeignKey("CategoriaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("casos_categoria_id_foreign");

                    b.HasOne("Fixa.Api.Modelos.Entidades.UnidadResponsable", "Unidad")
                        .WithMany("Casos")
                        .HasForeignKey("UnidadId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("casos_unidad_id_foreign");

                    b.Navigation("Categoria");

                    b.Navigation("Unidad");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Categoria", b =>
                {
                    b.HasOne("Fixa.Api.Modelos.Entidades.UnidadResponsable", "Unidad")
                        .WithMany("Categorias")
                        .HasForeignKey("UnidadId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("categorias_unidad_id_foreign");

                    b.Navigation("Unidad");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Cuadrilla", b =>
                {
                    b.HasOne("Fixa.Api.Modelos.Entidades.UnidadResponsable", "Unidad")
                        .WithMany("Cuadrillas")
                        .HasForeignKey("UnidadId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("cuadrillas_unidad_id_foreign");

                    b.Navigation("Unidad");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Derivacion", b =>
                {
                    b.HasOne("Fixa.Api.Modelos.Entidades.Caso", "Caso")
                        .WithMany("Derivaciones")
                        .HasForeignKey("CasoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("derivaciones_caso_id_foreign");

                    b.HasOne("Fixa.Api.Modelos.Entidades.EntidadExterna", "Entidad")
                        .WithMany("Derivaciones")
                        .HasForeignKey("EntidadId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("derivaciones_entidad_id_foreign");

                    b.HasOne("Fixa.Api.Modelos.Entidades.Usuario", "Responsable")
                        .WithMany("Derivaciones")
                        .HasForeignKey("ResponsableId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("derivaciones_responsable_id_foreign");

                    b.Navigation("Caso");

                    b.Navigation("Entidad");

                    b.Navigation("Responsable");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.EventoHistorial", b =>
                {
                    b.HasOne("Fixa.Api.Modelos.Entidades.Caso", "Caso")
                        .WithMany("EventosHistorial")
                        .HasForeignKey("CasoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("eventos_historial_caso_id_foreign");

                    b.HasOne("Fixa.Api.Modelos.Entidades.Usuario", "Usuario")
                        .WithMany("EventosHistorial")
                        .HasForeignKey("UsuarioId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("eventos_historial_usuario_id_foreign");

                    b.Navigation("Caso");

                    b.Navigation("Usuario");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Evidencia", b =>
                {
                    b.HasOne("Fixa.Api.Modelos.Entidades.Intervencion", "Intervencion")
                        .WithMany("Evidencias")
                        .HasForeignKey("IntervencionId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("evidencias_intervencion_id_foreign");

                    b.Navigation("Intervencion");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.FotoReporte", b =>
                {
                    b.HasOne("Fixa.Api.Modelos.Entidades.Reporte", "Reporte")
                        .WithMany("FotosReporte")
                        .HasForeignKey("ReporteId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fotos_reporte_reporte_id_foreign");

                    b.Navigation("Reporte");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Intervencion", b =>
                {
                    b.HasOne("Fixa.Api.Modelos.Entidades.Caso", "Caso")
                        .WithMany("Intervenciones")
                        .HasForeignKey("CasoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("intervenciones_caso_id_foreign");

                    b.HasOne("Fixa.Api.Modelos.Entidades.Usuario", "Supervisor")
                        .WithMany("IntervencionesComoSupervisor")
                        .HasForeignKey("SupervisorId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("intervenciones_supervisor_id_foreign");

                    b.HasOne("Fixa.Api.Modelos.Entidades.Usuario", "Tecnico")
                        .WithMany("IntervencionesComoTecnico")
                        .HasForeignKey("TecnicoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("intervenciones_tecnico_id_foreign");

                    b.Navigation("Caso");

                    b.Navigation("Supervisor");

                    b.Navigation("Tecnico");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.MetaAtencion", b =>
                {
                    b.HasOne("Fixa.Api.Modelos.Entidades.Categoria", "Categoria")
                        .WithMany("MetasAtencion")
                        .HasForeignKey("CategoriaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("metas_atencion_categoria_id_foreign");

                    b.Navigation("Categoria");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Notificacion", b =>
                {
                    b.HasOne("Fixa.Api.Modelos.Entidades.EventoHistorial", "Evento")
                        .WithMany("Notificaciones")
                        .HasForeignKey("EventoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("notificaciones_evento_id_foreign");

                    b.HasOne("Fixa.Api.Modelos.Entidades.Reporte", "Reporte")
                        .WithMany("Notificaciones")
                        .HasForeignKey("ReporteId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("notificaciones_reporte_id_foreign");

                    b.Navigation("Evento");

                    b.Navigation("Reporte");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Programacion", b =>
                {
                    b.HasOne("Fixa.Api.Modelos.Entidades.Caso", "Caso")
                        .WithMany("Programaciones")
                        .HasForeignKey("CasoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("programaciones_caso_id_foreign");

                    b.HasOne("Fixa.Api.Modelos.Entidades.Cuadrilla", "Cuadrilla")
                        .WithMany("Programaciones")
                        .HasForeignKey("CuadrillaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("programaciones_cuadrilla_id_foreign");

                    b.Navigation("Caso");

                    b.Navigation("Cuadrilla");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Reporte", b =>
                {
                    b.HasOne("Fixa.Api.Modelos.Entidades.Caso", "Caso")
                        .WithMany("Reportes")
                        .HasForeignKey("CasoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("reportes_caso_id_foreign");

                    b.HasOne("Fixa.Api.Modelos.Entidades.Distrito", "Distrito")
                        .WithMany("Reportes")
                        .HasForeignKey("DistritoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("reportes_distrito_id_foreign");

                    b.HasOne("Fixa.Api.Modelos.Entidades.Usuario", "Operador")
                        .WithMany("Reportes")
                        .HasForeignKey("OperadorId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("reportes_operador_id_foreign");

                    b.Navigation("Caso");

                    b.Navigation("Distrito");

                    b.Navigation("Operador");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.SolicitudRevision", b =>
                {
                    b.HasOne("Fixa.Api.Modelos.Entidades.Reporte", "Reporte")
                        .WithMany("SolicitudesRevision")
                        .HasForeignKey("ReporteId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("solicitudes_revision_reporte_id_foreign");

                    b.HasOne("Fixa.Api.Modelos.Entidades.Usuario", "Supervisor")
                        .WithMany("SolicitudesRevision")
                        .HasForeignKey("SupervisorId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("solicitudes_revision_supervisor_id_foreign");

                    b.Navigation("Reporte");

                    b.Navigation("Supervisor");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Usuario", b =>
                {
                    b.HasOne("Fixa.Api.Modelos.Entidades.Cuadrilla", "Cuadrilla")
                        .WithMany("Usuarios")
                        .HasForeignKey("CuadrillaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("usuarios_cuadrilla_id_foreign");

                    b.HasOne("Fixa.Api.Modelos.Entidades.Distrito", "Distrito")
                        .WithMany("Usuarios")
                        .HasForeignKey("DistritoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("usuarios_distrito_id_foreign");

                    b.HasOne("Fixa.Api.Modelos.Entidades.UnidadResponsable", "Unidad")
                        .WithMany("Usuarios")
                        .HasForeignKey("UnidadId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("usuarios_unidad_id_foreign");

                    b.Navigation("Cuadrilla");

                    b.Navigation("Distrito");

                    b.Navigation("Unidad");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Caso", b =>
                {
                    b.Navigation("Derivaciones");

                    b.Navigation("EventosHistorial");

                    b.Navigation("Intervenciones");

                    b.Navigation("Programaciones");

                    b.Navigation("Reportes");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Categoria", b =>
                {
                    b.Navigation("Casos");

                    b.Navigation("MetasAtencion");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Cuadrilla", b =>
                {
                    b.Navigation("Programaciones");

                    b.Navigation("Usuarios");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Distrito", b =>
                {
                    b.Navigation("Reportes");

                    b.Navigation("Usuarios");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.EntidadExterna", b =>
                {
                    b.Navigation("Derivaciones");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.EventoHistorial", b =>
                {
                    b.Navigation("Notificaciones");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Intervencion", b =>
                {
                    b.Navigation("Evidencias");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Reporte", b =>
                {
                    b.Navigation("FotosReporte");

                    b.Navigation("Notificaciones");

                    b.Navigation("SolicitudesRevision");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.UnidadResponsable", b =>
                {
                    b.Navigation("Casos");

                    b.Navigation("Categorias");

                    b.Navigation("Cuadrillas");

                    b.Navigation("Usuarios");
                });

            modelBuilder.Entity("Fixa.Api.Modelos.Entidades.Usuario", b =>
                {
                    b.Navigation("Derivaciones");

                    b.Navigation("EventosHistorial");

                    b.Navigation("IntervencionesComoSupervisor");

                    b.Navigation("IntervencionesComoTecnico");

                    b.Navigation("Reportes");

                    b.Navigation("SolicitudesRevision");
                });
#pragma warning restore 612, 618
        }
    }
}
