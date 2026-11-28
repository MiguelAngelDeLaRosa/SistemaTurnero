using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Turnero.Migrations
{
    /// <inheritdoc />
    public partial class ConsecutivoFechaTurno : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Turnos_IdTipoServicio_FechaEmision",
                table: "Turnos");

            migrationBuilder.AddColumn<int>(
                name: "Consecutivo",
                table: "Turnos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaTurno",
                table: "Turnos",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            // Relleno de turnos ya existentes: sin esto todos quedarían con Consecutivo 0
            // y la misma FechaTurno, y el índice único fallaría al crearse.
            // FechaTurno se toma de la fecha UTC de FechaEmision (aproximación para datos previos).
            migrationBuilder.Sql(@"
                UPDATE ""Turnos""
                SET ""FechaTurno"" = (""FechaEmision"" AT TIME ZONE 'UTC')::date;");

            // Consecutivo = posición del turno dentro de su tipo de servicio y día, en orden de creación
            migrationBuilder.Sql(@"
                UPDATE ""Turnos"" AS t
                SET ""Consecutivo"" = n.""Fila""
                FROM (
                    SELECT ""IdTurno"",
                           ROW_NUMBER() OVER (PARTITION BY ""IdTipoServicio"", ""FechaTurno""
                                              ORDER BY ""IdTurno"") AS ""Fila""
                    FROM ""Turnos""
                ) AS n
                WHERE t.""IdTurno"" = n.""IdTurno"";");

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_IdTipoServicio_FechaTurno_Consecutivo",
                table: "Turnos",
                columns: new[] { "IdTipoServicio", "FechaTurno", "Consecutivo" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Turnos_IdTipoServicio_FechaTurno_Consecutivo",
                table: "Turnos");

            migrationBuilder.DropColumn(
                name: "Consecutivo",
                table: "Turnos");

            migrationBuilder.DropColumn(
                name: "FechaTurno",
                table: "Turnos");

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_IdTipoServicio_FechaEmision",
                table: "Turnos",
                columns: new[] { "IdTipoServicio", "FechaEmision" });
        }
    }
}
