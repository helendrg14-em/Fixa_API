using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fixa.Api.Datos.Migraciones
{
    // La columna la define Laravel (dueño del esquema); IF NOT EXISTS permite desplegar la API antes que el panel.
    public partial class EliminacionDeReportes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE reportes ADD COLUMN IF NOT EXISTS eliminado_en timestamp(0) without time zone;");
            migrationBuilder.Sql("ALTER TABLE casos ADD COLUMN IF NOT EXISTS eliminado_en timestamp(0) without time zone;");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
