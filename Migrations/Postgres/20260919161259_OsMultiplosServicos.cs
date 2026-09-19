using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace senyth.Migrations.Postgres
{
    /// <inheritdoc />
    public partial class OsMultiplosServicos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OsServicoDB",
                schema: "public",
                columns: table => new
                {
                    IdOs = table.Column<int>(type: "integer", nullable: false),
                    IdServico = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OsServicoDB", x => new { x.IdOs, x.IdServico });
                    table.ForeignKey(
                        name: "FK_OsServicoDB_OsDB_IdOs",
                        column: x => x.IdOs,
                        principalSchema: "public",
                        principalTable: "OsDB",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OsServicoDB_ServicoDB_IdServico",
                        column: x => x.IdServico,
                        principalSchema: "public",
                        principalTable: "ServicoDB",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OsServicoDB_IdServico",
                schema: "public",
                table: "OsServicoDB",
                column: "IdServico");

            migrationBuilder.Sql("""
                ALTER TABLE public."OsServicoDB" ENABLE ROW LEVEL SECURITY;

                INSERT INTO public."OsServicoDB" ("IdOs", "IdServico")
                SELECT "Id", "IdServico" FROM public."OsDB"
                WHERE "IdServico" > 0
                ON CONFLICT ("IdOs", "IdServico") DO NOTHING;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OsServicoDB",
                schema: "public");
        }
    }
}
