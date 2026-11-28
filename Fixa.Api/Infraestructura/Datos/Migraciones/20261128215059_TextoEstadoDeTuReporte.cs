using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fixa.Api.Infraestructura.Datos.Migraciones
{
    /// <inheritdoc />
    public partial class TextoEstadoDeTuReporte : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 1L,
                column: "cuerpo",
                value: "Estado de tu Reporte: {estado}");

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 2L,
                column: "cuerpo",
                value: "Estado de tu Reporte: {estado}");

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 3L,
                column: "cuerpo",
                value: "Estado de tu Reporte: {estado}");

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 4L,
                column: "cuerpo",
                value: "Estado de tu Reporte: {estado}");

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 5L,
                column: "cuerpo",
                value: "Estado de tu Reporte: {estado}");

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 6L,
                column: "cuerpo",
                value: "Estado de tu Reporte: {estado}");

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 7L,
                column: "cuerpo",
                value: "Estado de tu Reporte: {estado}");

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 8L,
                column: "cuerpo",
                value: "Estado de tu Reporte: {estado}");

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 9L,
                column: "cuerpo",
                value: "Estado de tu Reporte: {estado}");

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 10L,
                column: "cuerpo",
                value: "Estado de tu Reporte: {estado}");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 1L,
                column: "cuerpo",
                value: "Estado Reporte en: {estado}");

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 2L,
                column: "cuerpo",
                value: "Estado Reporte en: {estado}");

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 3L,
                column: "cuerpo",
                value: "Estado Reporte en: {estado}");

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 4L,
                column: "cuerpo",
                value: "Estado Reporte en: {estado}");

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 5L,
                column: "cuerpo",
                value: "Estado Reporte en: {estado}");

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 6L,
                column: "cuerpo",
                value: "Estado Reporte en: {estado}");

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 7L,
                column: "cuerpo",
                value: "Estado Reporte en: {estado}");

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 8L,
                column: "cuerpo",
                value: "Estado Reporte en: {estado}");

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 9L,
                column: "cuerpo",
                value: "Estado Reporte en: {estado}");

            migrationBuilder.UpdateData(
                table: "plantillas_notificacion",
                keyColumn: "id",
                keyValue: 10L,
                column: "cuerpo",
                value: "Estado Reporte en: {estado}");
        }
    }
}
