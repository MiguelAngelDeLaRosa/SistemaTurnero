using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Turnero.Migrations
{
    /// <inheritdoc />
    public partial class ConsecutivoUnicoPorDia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Turnos_IdTipoServicio_FechaTurno_Consecutivo",
                table: "Turnos");

            // Antes cada tipo de servicio tenía su propio consecutivo, así que en un mismo día
            // puede haber repetidos; se renumeran en orden de llegada antes de crear el índice único
            migrationBuilder.Sql(RenumerarSql(@"PARTITION BY t.""FechaTurno"""));

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_FechaTurno_Consecutivo",
                table: "Turnos",
                columns: new[] { "FechaTurno", "Consecutivo" },
                unique: true);

            // Antes lo cubría el índice compuesto que empezaba por IdTipoServicio; la FK lo necesita
            migrationBuilder.CreateIndex(
                name: "IX_Turnos_IdTipoServicio",
                table: "Turnos",
                column: "IdTipoServicio");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Turnos_FechaTurno_Consecutivo",
                table: "Turnos");

            migrationBuilder.DropIndex(
                name: "IX_Turnos_IdTipoServicio",
                table: "Turnos");

            // Regresa a un consecutivo por tipo de servicio y día
            migrationBuilder.Sql(RenumerarSql(@"PARTITION BY t.""IdTipoServicio"", t.""FechaTurno"""));

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_IdTipoServicio_FechaTurno_Consecutivo",
                table: "Turnos",
                columns: new[] { "IdTipoServicio", "FechaTurno", "Consecutivo" },
                unique: true);
        }

        /// <summary>
        /// Recalcula Consecutivo (orden de llegada dentro de la partición) y NumeroTurno
        /// ("SIGLAS-000", igual que TomarTurno: mínimo 3 dígitos sin cortar los mayores a 999).
        /// </summary>
        private static string RenumerarSql(string Particion) => $@"
            UPDATE ""Turnos"" AS t
            SET ""Consecutivo"" = n.""Fila"",
                ""NumeroTurno"" = upper(ts.""Siglas"") || '-' || lpad(n.""Fila""::text, greatest(3, length(n.""Fila""::text)), '0')
            FROM (
                SELECT t.""IdTurno"",
                       ROW_NUMBER() OVER ({Particion} ORDER BY t.""FechaEmision"", t.""IdTurno"") AS ""Fila""
                FROM ""Turnos"" AS t
            ) AS n,
            ""TiposServicio"" AS ts
            WHERE t.""IdTurno"" = n.""IdTurno""
              AND ts.""IdTipoServicio"" = t.""IdTipoServicio"";";
    }
}
