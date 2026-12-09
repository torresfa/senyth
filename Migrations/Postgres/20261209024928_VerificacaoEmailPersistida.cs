using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace senyth.Migrations.Postgres
{
    /// <inheritdoc />
    public partial class VerificacaoEmailPersistida : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Valor",
                schema: "public",
                table: "ServicoDB",
                type: "numeric(12,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<string>(
                name: "NomeArquivo",
                schema: "public",
                table: "OsImagemDB",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EmailVerificacaoDB",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Email = table.Column<string>(type: "text", nullable: false),
                    CodigoHash = table.Column<string>(type: "text", nullable: false),
                    ExpiraEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Tentativas = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailVerificacaoDB", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmailVerificacaoDB_Email",
                schema: "public",
                table: "EmailVerificacaoDB",
                column: "Email",
                unique: true);

            migrationBuilder.Sql("""ALTER TABLE public."EmailVerificacaoDB" ENABLE ROW LEVEL SECURITY;""");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmailVerificacaoDB",
                schema: "public");

            migrationBuilder.DropColumn(
                name: "NomeArquivo",
                schema: "public",
                table: "OsImagemDB");

            migrationBuilder.AlterColumn<int>(
                name: "Valor",
                schema: "public",
                table: "ServicoDB",
                type: "integer",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(12,2)");
        }
    }
}
