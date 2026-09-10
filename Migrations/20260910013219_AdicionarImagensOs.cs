using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace senyth.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarImagensOs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OsImagemDB",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    IdOs = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Url = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OsImagemDB", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OsImagemDB_OsDB_IdOs",
                        column: x => x.IdOs,
                        principalTable: "OsDB",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OsImagemDB_IdOs",
                table: "OsImagemDB",
                column: "IdOs");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OsImagemDB");
        }
    }
}
