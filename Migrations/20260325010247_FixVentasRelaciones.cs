using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DealerSystem.Migrations
{
    /// <inheritdoc />
    public partial class FixVentasRelaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Vehiculos",
                table: "Ventas",
                newName: "VehiculosId");

            migrationBuilder.RenameColumn(
                name: "Comprador",
                table: "Ventas",
                newName: "CompradorId");

            migrationBuilder.AddColumn<decimal>(
                name: "PrecioCompra",
                table: "Vehiculos",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_CompradorId",
                table: "Ventas",
                column: "CompradorId");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_VehiculosId",
                table: "Ventas",
                column: "VehiculosId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Compradores_CompradorId",
                table: "Ventas",
                column: "CompradorId",
                principalTable: "Compradores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Vehiculos_VehiculosId",
                table: "Ventas",
                column: "VehiculosId",
                principalTable: "Vehiculos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Compradores_CompradorId",
                table: "Ventas");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Vehiculos_VehiculosId",
                table: "Ventas");

            migrationBuilder.DropIndex(
                name: "IX_Ventas_CompradorId",
                table: "Ventas");

            migrationBuilder.DropIndex(
                name: "IX_Ventas_VehiculosId",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "PrecioCompra",
                table: "Vehiculos");

            migrationBuilder.RenameColumn(
                name: "VehiculosId",
                table: "Ventas",
                newName: "Vehiculos");

            migrationBuilder.RenameColumn(
                name: "CompradorId",
                table: "Ventas",
                newName: "Comprador");
        }
    }
}
