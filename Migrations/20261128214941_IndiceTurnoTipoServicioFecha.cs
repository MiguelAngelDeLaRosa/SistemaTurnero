using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Turnero.Migrations
{
    /// <inheritdoc />
    public partial class IndiceTurnoTipoServicioFecha : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Turnos_IdTipoServicio",
                table: "Turnos");

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_IdTipoServicio_FechaEmision",
                table: "Turnos",
                columns: new[] { "IdTipoServicio", "FechaEmision" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Turnos_IdTipoServicio_FechaEmision",
                table: "Turnos");

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_IdTipoServicio",
                table: "Turnos",
                column: "IdTipoServicio");
        }
    }
}
