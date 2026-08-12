using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogicaAccesoDatos.Migrations
{
    /// <inheritdoc />
    public partial class MuchosAMuchos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipos_Prestamos_PrestamoId",
                table: "Equipos");

            migrationBuilder.DropIndex(
                name: "IX_Equipos_PrestamoId",
                table: "Equipos");

            migrationBuilder.DropColumn(
                name: "PrestamoId",
                table: "Equipos");

            migrationBuilder.CreateTable(
                name: "EquipoPrestamo",
                columns: table => new
                {
                    EquiposId = table.Column<int>(type: "int", nullable: false),
                    PrestamosId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipoPrestamo", x => new { x.EquiposId, x.PrestamosId });
                    table.ForeignKey(
                        name: "FK_EquipoPrestamo_Equipos_EquiposId",
                        column: x => x.EquiposId,
                        principalTable: "Equipos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EquipoPrestamo_Prestamos_PrestamosId",
                        column: x => x.PrestamosId,
                        principalTable: "Prestamos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EquipoPrestamo_PrestamosId",
                table: "EquipoPrestamo",
                column: "PrestamosId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EquipoPrestamo");

            migrationBuilder.AddColumn<int>(
                name: "PrestamoId",
                table: "Equipos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Equipos_PrestamoId",
                table: "Equipos",
                column: "PrestamoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipos_Prestamos_PrestamoId",
                table: "Equipos",
                column: "PrestamoId",
                principalTable: "Prestamos",
                principalColumn: "Id");
        }
    }
}
