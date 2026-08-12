using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogicaAccesoDatos.Migrations
{
    /// <inheritdoc />
    public partial class Equipos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TipoMontura",
                table: "Equipos",
                newName: "Tipo");

            migrationBuilder.RenameColumn(
                name: "TamanioPixelMicras",
                table: "Equipos",
                newName: "TamanoPixelMicras");

            migrationBuilder.AddColumn<decimal>(
                name: "CampoVisionGrados",
                table: "Equipos",
                type: "decimal(18,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CampoVisionGrados",
                table: "Equipos");

            migrationBuilder.RenameColumn(
                name: "Tipo",
                table: "Equipos",
                newName: "TipoMontura");

            migrationBuilder.RenameColumn(
                name: "TamanoPixelMicras",
                table: "Equipos",
                newName: "TamanioPixelMicras");
        }
    }
}
