using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DealerSystem.Migrations
{
    public partial class ContratosFinanciamiento : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // CREAR TABLA CONTRATOS
            migrationBuilder.CreateTable(
                name: "Contratos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),

                    Vehiculos = table.Column<int>(type: "int", nullable: false),

                    Comprador = table.Column<int>(type: "int", nullable: false),

                    Precio = table.Column<decimal>(type: "decimal(18,2)", nullable: false),

                    TipoContrato = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    Cuotas = table.Column<int>(type: "int", nullable: false),

                    Inicial = table.Column<decimal>(type: "decimal(18,2)", nullable: false),

                    CuotaMensual = table.Column<decimal>(type: "decimal(18,2)", nullable: false),

                    Observacion = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    ArchivoPDF = table.Column<byte[]>(type: "varbinary(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contratos", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Contratos");
        }
    }
}