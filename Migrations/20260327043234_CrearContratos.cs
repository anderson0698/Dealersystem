using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DealerSystem.Migrations
{
    /// <inheritdoc />
    public partial class CrearContratos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ActosVenta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompradorNombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompradorCedula = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VehiculoTipo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VehiculoMarca = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VehiculoModelo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VehiculoAno = table.Column<int>(type: "int", nullable: false),
                    VehiculoColor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VehiculoPlaca = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VehiculoChasis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FechaContrato = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NotarioNombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NotarioMatricula = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActosVenta", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CartasBanco",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClienteNombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Banco = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaContrato = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartasBanco", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FormulariosDescargo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompradorNombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompradorCedula = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VehiculoMarca = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VehiculoModelo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaContrato = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormulariosDescargo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PagaresNotaria",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeudorNombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DeudorCedula = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FechaPago = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AcreedorNombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Condiciones = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaContrato = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PagaresNotaria", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActosVenta");

            migrationBuilder.DropTable(
                name: "CartasBanco");

            migrationBuilder.DropTable(
                name: "FormulariosDescargo");

            migrationBuilder.DropTable(
                name: "PagaresNotaria");
        }
    }
}
