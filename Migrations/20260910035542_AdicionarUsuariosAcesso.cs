using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace senyth.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarUsuariosAcesso : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UsuarioDB",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Email = table.Column<string>(type: "NVARCHAR2(450)", nullable: true),
                    SenhaHash = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    Nivel = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuarioDB", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioDB_Email",
                table: "UsuarioDB",
                column: "Email",
                unique: true,
                filter: "\"Email\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UsuarioDB");
        }
    }
}
