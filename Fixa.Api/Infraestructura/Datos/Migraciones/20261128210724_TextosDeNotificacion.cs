using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fixa.Api.Infraestructura.Datos.Migraciones
{
    /// <inheritdoc />
    public partial class TextosDeNotificacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 1L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Estado Reporte en: {estado}", new DateTime(2026, 11, 28, 18, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: reporte {codigo}" });

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 2L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Estado Reporte en: {estado}", new DateTime(2026, 11, 28, 18, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: reporte {codigo}" });

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 3L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Estado Reporte en: {estado}", new DateTime(2026, 11, 28, 18, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: reporte {codigo}" });

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 4L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Estado Reporte en: {estado}", new DateTime(2026, 11, 28, 18, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: reporte {codigo}" });

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 5L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Estado Reporte en: {estado}", new DateTime(2026, 11, 28, 18, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: reporte {codigo}" });

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 6L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Estado Reporte en: {estado}", new DateTime(2026, 11, 28, 18, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: reporte {codigo}" });

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 7L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Estado Reporte en: {estado}", new DateTime(2026, 11, 28, 18, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: reporte {codigo}" });

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 8L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Estado Reporte en: {estado}", new DateTime(2026, 11, 28, 18, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: reporte {codigo}" });

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 9L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Estado Reporte en: {estado}", new DateTime(2026, 11, 28, 18, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: reporte {codigo}" });

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 10L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Estado Reporte en: {estado}", new DateTime(2026, 11, 28, 18, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: reporte {codigo}" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 1L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Recibimos tu reporte {codigo}. Te avisaremos cuando avance.", new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: tu reporte cambió de estado" });

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 2L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Tu reporte {codigo} está en revisión por la unidad responsable.", new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: tu reporte cambió de estado" });

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 3L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Tu reporte {codigo} fue asignado a la unidad que lo atenderá.", new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: tu reporte cambió de estado" });

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 4L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Tu reporte {codigo} ya tiene una cuadrilla y una fecha de atención.", new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: tu reporte cambió de estado" });

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 5L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Una cuadrilla está atendiendo tu reporte {codigo}.", new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: tu reporte cambió de estado" });

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 6L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "El trabajo de tu reporte {codigo} se está verificando.", new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: tu reporte cambió de estado" });

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 7L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Tu reporte {codigo} fue atendido. Confirma en la app si quedaste conforme.", new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: tu reporte cambió de estado" });

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 8L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Tu reporte {codigo} no pudo ser atendido. Revisa el motivo en la app.", new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: tu reporte cambió de estado" });

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 9L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Tu reporte {codigo} se unió a otro caso del mismo problema.", new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: tu reporte cambió de estado" });

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 10L,
                columns: new[] { "cuerpo", "fecha_actualizacion", "titulo" },
                values: new object[] { "Tu reporte {codigo} fue derivado a la entidad que corresponde.", new DateTime(2026, 11, 27, 8, 0, 0, 0, DateTimeKind.Unspecified), "FIXA: tu reporte cambió de estado" });
        }
    }
}
