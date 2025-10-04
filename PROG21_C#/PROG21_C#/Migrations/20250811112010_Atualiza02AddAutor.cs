using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PROG21_C_.Migrations
{
    /// <inheritdoc />
    public partial class Atualiza02AddAutor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Autor",
                table: "Livro",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Autor",
                table: "Livro");
        }
    }
}
