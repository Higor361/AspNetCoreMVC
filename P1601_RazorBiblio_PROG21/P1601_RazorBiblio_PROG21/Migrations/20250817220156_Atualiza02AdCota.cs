using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace P1601_RazorBiblio_PROG21.Migrations
{
    /// <inheritdoc />
    public partial class Atualiza02AdCota : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Cota",
                table: "Livros",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cota",
                table: "Livros");
        }
    }
}
