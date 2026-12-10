using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIMateriales2026Rista.Migrations
{
    /// <inheritdoc />
    public partial class CrearOrdenesProduccion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OrdenesProduccion",
                columns: table => new
                {
                    OrdenProduccionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroOrden = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductoID = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    FechaFabricacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CostoTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesProduccion", x => x.OrdenProduccionID);
                    table.ForeignKey(
                        name: "FK_OrdenesProduccion_Productos_ProductoID",
                        column: x => x.ProductoID,
                        principalTable: "Productos",
                        principalColumn: "ProductoID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DetallesOrdenProduccion",
                columns: table => new
                {
                    DetalleOrdenProduccionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrdenProduccionID = table.Column<int>(type: "int", nullable: false),
                    MaterialID = table.Column<int>(type: "int", nullable: false),
                    DescripcionMaterial = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CantidadPorUnidad = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CantidadNecesaria = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesOrdenProduccion", x => x.DetalleOrdenProduccionID);
                    table.ForeignKey(
                        name: "FK_DetallesOrdenProduccion_Materiales_MaterialID",
                        column: x => x.MaterialID,
                        principalTable: "Materiales",
                        principalColumn: "MaterialID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DetallesOrdenProduccion_OrdenesProduccion_OrdenProduccionID",
                        column: x => x.OrdenProduccionID,
                        principalTable: "OrdenesProduccion",
                        principalColumn: "OrdenProduccionID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DetallesOrdenProduccion_MaterialID",
                table: "DetallesOrdenProduccion",
                column: "MaterialID");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesOrdenProduccion_OrdenProduccionID",
                table: "DetallesOrdenProduccion",
                column: "OrdenProduccionID");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesProduccion_ProductoID",
                table: "OrdenesProduccion",
                column: "ProductoID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetallesOrdenProduccion");

            migrationBuilder.DropTable(
                name: "OrdenesProduccion");
        }
    }
}
