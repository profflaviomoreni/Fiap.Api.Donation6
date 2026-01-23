using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fiap.Api.Donation6.Migrations
{
    /// <inheritdoc />
    public partial class Categoria_Index_Nome_Unico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Categoria_NomeCategoria",
                table: "Categoria");

            migrationBuilder.CreateIndex(
                name: "IX_Categoria_NomeCategoria",
                table: "Categoria",
                column: "NomeCategoria",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Categoria_NomeCategoria",
                table: "Categoria");

            migrationBuilder.CreateIndex(
                name: "IX_Categoria_NomeCategoria",
                table: "Categoria",
                column: "NomeCategoria");
        }
    }
}
