using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace P1504_MVCBiblio3_PROG21.Migrations
{
    /// <inheritdoc />
    public partial class Atualiza01 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Leitores",
                columns: table => new
                {
                    IDLeitor = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Leitores", x => x.IDLeitor);
                });

            migrationBuilder.CreateTable(
                name: "Livros",
                columns: table => new
                {
                    IDLivro = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Autor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cota = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Livros", x => x.IDLivro);
                });

            migrationBuilder.CreateTable(
                name: "Requisicoes",
                columns: table => new
                {
                    IDRequisicao = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IDLivro = table.Column<int>(type: "int", nullable: false),
                    IDLeitor = table.Column<int>(type: "int", nullable: false),
                    DataLevantamento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataEntrega = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Requisicoes", x => x.IDRequisicao);
                    table.ForeignKey(
                        name: "FK_Requisicoes_Leitores_IDLeitor",
                        column: x => x.IDLeitor,
                        principalTable: "Leitores",
                        principalColumn: "IDLeitor",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Requisicoes_Livros_IDLivro",
                        column: x => x.IDLivro,
                        principalTable: "Livros",
                        principalColumn: "IDLivro",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Requisicoes_IDLeitor",
                table: "Requisicoes",
                column: "IDLeitor");

            migrationBuilder.CreateIndex(
                name: "IX_Requisicoes_IDLivro",
                table: "Requisicoes",
                column: "IDLivro");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Requisicoes");

            migrationBuilder.DropTable(
                name: "Leitores");

            migrationBuilder.DropTable(
                name: "Livros");
        }
    }
}
