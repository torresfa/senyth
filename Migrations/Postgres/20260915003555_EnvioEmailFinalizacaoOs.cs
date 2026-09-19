using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace senyth.Migrations.Postgres
{
    /// <inheritdoc />
    public partial class EnvioEmailFinalizacaoOs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EmailFinalizacaoEnviadoEm",
                schema: "public",
                table: "OsDB",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmailFinalizacaoErro",
                schema: "public",
                table: "OsDB",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmailFinalizacaoEnviadoEm",
                schema: "public",
                table: "OsDB");

            migrationBuilder.DropColumn(
                name: "EmailFinalizacaoErro",
                schema: "public",
                table: "OsDB");
        }
    }
}
