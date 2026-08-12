using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogicaAccesoDatos.Migrations
{
    /// <inheritdoc />
    public partial class AjustesDireccion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Direccion_Valor",
                table: "Usuarios",
                newName: "Direccion_NumeroPuerta");

            migrationBuilder.AddColumn<string>(
                name: "Direccion_Calle",
                table: "Usuarios",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Direccion_Calle",
                table: "Usuarios");

            migrationBuilder.RenameColumn(
                name: "Direccion_NumeroPuerta",
                table: "Usuarios",
                newName: "Direccion_Valor");
        }
    }
}
