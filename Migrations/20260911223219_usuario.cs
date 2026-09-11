using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace senyth.Migrations
{
    /// <inheritdoc />
    public partial class usuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Migração mantida como marcador de compatibilidade. As alterações de
            // usuário já foram aplicadas por AdicionarNomeUsuario; não remova
            // índices de outras entidades aqui.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Sem reversão: esta migração não executa operações.
        }
    }
}
