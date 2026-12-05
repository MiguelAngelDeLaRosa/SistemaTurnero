using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Turnero.Migrations
{
    /// <inheritdoc />
    public partial class EntidadEstado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Orden ajustado a mano (EF borraba primero la columna Estado): el catálogo y la nueva
            // columna se crean antes para poder convertir los estados de los turnos existentes
            migrationBuilder.CreateTable(
                name: "Estados",
                columns: table => new
                {
                    IdEstado = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NumeroEstatus = table.Column<int>(type: "integer", nullable: false),
                    Estatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estados", x => x.IdEstado);
                    table.UniqueConstraint("AK_Estados_NumeroEstatus", x => x.NumeroEstatus);
                });

            migrationBuilder.InsertData(
                table: "Estados",
                columns: new[] { "IdEstado", "Estatus", "NumeroEstatus" },
                values: new object[,]
                {
                    { 1, "Esperando", 1 },
                    { 2, "Llamando", 2 },
                    { 3, "En servicio", 3 },
                    { 4, "Completado", 4 },
                    { 5, "Cancelado", 5 },
                    { 6, "No se presentó", 6 }
                });

            migrationBuilder.AddColumn<int>(
                name: "NumeroEstatus",
                table: "Turnos",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            // Convierte el texto del enum guardado antes a su número
            migrationBuilder.Sql(@"
                UPDATE ""Turnos"" SET ""NumeroEstatus"" = CASE ""Estado""
                    WHEN 'Esperando'  THEN 1
                    WHEN 'Llamando'   THEN 2
                    WHEN 'EnServicio' THEN 3
                    WHEN 'Completado' THEN 4
                    WHEN 'Cancelado'  THEN 5
                    WHEN 'NoShow'     THEN 6
                    ELSE 1
                END;");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Turnos");

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_NumeroEstatus",
                table: "Turnos",
                column: "NumeroEstatus");

            migrationBuilder.AddForeignKey(
                name: "FK_Turnos_Estados_NumeroEstatus",
                table: "Turnos",
                column: "NumeroEstatus",
                principalTable: "Estados",
                principalColumn: "NumeroEstatus",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Turnos_Estados_NumeroEstatus",
                table: "Turnos");

            migrationBuilder.DropIndex(
                name: "IX_Turnos_NumeroEstatus",
                table: "Turnos");

            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "Turnos",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Esperando");

            // Regresa el número al texto del enum antes de borrar la columna nueva
            migrationBuilder.Sql(@"
                UPDATE ""Turnos"" SET ""Estado"" = CASE ""NumeroEstatus""
                    WHEN 1 THEN 'Esperando'
                    WHEN 2 THEN 'Llamando'
                    WHEN 3 THEN 'EnServicio'
                    WHEN 4 THEN 'Completado'
                    WHEN 5 THEN 'Cancelado'
                    WHEN 6 THEN 'NoShow'
                    ELSE 'Esperando'
                END;");

            migrationBuilder.DropColumn(
                name: "NumeroEstatus",
                table: "Turnos");

            migrationBuilder.DropTable(
                name: "Estados");
        }
    }
}
