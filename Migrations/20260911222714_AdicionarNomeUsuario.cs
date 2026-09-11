using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace senyth.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarNomeUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NomeUsuario",
                table: "UsuarioDB",
                type: "NVARCHAR2(2000)", nullable: false, defaultValue: "");

            migrationBuilder.CreateIndex(name: "IX_UsuarioDB_NomeUsuario", table: "UsuarioDB", column: "NomeUsuario", unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(name: "IX_UsuarioDB_NomeUsuario", table: "UsuarioDB");
            migrationBuilder.DropColumn(
                name: "NomeUsuario",
                table: "UsuarioDB");
        }
    }
}
