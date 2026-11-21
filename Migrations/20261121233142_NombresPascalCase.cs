using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Turnero.Migrations
{
    /// <inheritdoc />
    public partial class NombresPascalCase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "numeroTurno",
                table: "Turnos",
                newName: "NumeroTurno");

            migrationBuilder.RenameColumn(
                name: "estado",
                table: "Turnos",
                newName: "Estado");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NumeroTurno",
                table: "Turnos",
                newName: "numeroTurno");

            migrationBuilder.RenameColumn(
                name: "Estado",
                table: "Turnos",
                newName: "estado");
        }
    }
}
