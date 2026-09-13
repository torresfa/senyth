using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace senyth.Migrations.Postgres
{
    /// <inheritdoc />
    public partial class InitialSupabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.CreateTable(
                name: "ClienteDB",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "text", nullable: true),
                    Cpf = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true),
                    Celular = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClienteDB", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OsDB",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdCliente = table.Column<int>(type: "integer", nullable: false),
                    Relato = table.Column<string>(type: "text", nullable: true),
                    IdServico = table.Column<int>(type: "integer", nullable: false),
                    Prazo = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: true),
                    UsuarioFinalizacao = table.Column<string>(type: "text", nullable: true),
                    DataFinalizacao = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OsDB", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ServicoDB",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "text", nullable: true),
                    Descricao = table.Column<string>(type: "text", nullable: true),
                    Valor = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServicoDB", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UsuarioDB",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NomeUsuario = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    SenhaHash = table.Column<string>(type: "text", nullable: false),
                    Nivel = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuarioDB", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OsImagemDB",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdOs = table.Column<int>(type: "integer", nullable: false),
                    Url = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OsImagemDB", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OsImagemDB_OsDB_IdOs",
                        column: x => x.IdOs,
                        principalSchema: "public",
                        principalTable: "OsDB",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OsImagemDB_IdOs",
                schema: "public",
                table: "OsImagemDB",
                column: "IdOs");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioDB_Email",
                schema: "public",
                table: "UsuarioDB",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioDB_NomeUsuario",
                schema: "public",
                table: "UsuarioDB",
                column: "NomeUsuario",
                unique: true);

            // O portal usa sua API ASP.NET; não expor registros pela Data API do Supabase.
            // O proprietário das tabelas continua acessando-as pela conexão do backend.
            migrationBuilder.Sql("""
                ALTER TABLE public."ClienteDB" ENABLE ROW LEVEL SECURITY;
                ALTER TABLE public."ServicoDB" ENABLE ROW LEVEL SECURITY;
                ALTER TABLE public."OsDB" ENABLE ROW LEVEL SECURITY;
                ALTER TABLE public."OsImagemDB" ENABLE ROW LEVEL SECURITY;
                ALTER TABLE public."UsuarioDB" ENABLE ROW LEVEL SECURITY;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClienteDB",
                schema: "public");

            migrationBuilder.DropTable(
                name: "OsImagemDB",
                schema: "public");

            migrationBuilder.DropTable(
                name: "ServicoDB",
                schema: "public");

            migrationBuilder.DropTable(
                name: "UsuarioDB",
                schema: "public");

            migrationBuilder.DropTable(
                name: "OsDB",
                schema: "public");
        }
    }
}
