using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIMateriales2026Rista.Migrations
{
    /// <inheritdoc />
    public partial class EliminarCompProducto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetallesOrdenProduccion_Materiales_MaterialID",
                table: "DetallesOrdenProduccion");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialProductos_Productos_ProductoID",
                table: "MaterialProductos");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdenesProduccion_Productos_ProductoID",
                table: "OrdenesProduccion");

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesOrdenProduccion_Materiales_MaterialID",
                table: "DetallesOrdenProduccion",
                column: "MaterialID",
                principalTable: "Materiales",
                principalColumn: "MaterialID");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialProductos_Productos_ProductoID",
                table: "MaterialProductos",
                column: "ProductoID",
                principalTable: "Productos",
                principalColumn: "ProductoID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdenesProduccion_Productos_ProductoID",
                table: "OrdenesProduccion",
                column: "ProductoID",
                principalTable: "Productos",
                principalColumn: "ProductoID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetallesOrdenProduccion_Materiales_MaterialID",
                table: "DetallesOrdenProduccion");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialProductos_Productos_ProductoID",
                table: "MaterialProductos");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdenesProduccion_Productos_ProductoID",
                table: "OrdenesProduccion");

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesOrdenProduccion_Materiales_MaterialID",
                table: "DetallesOrdenProduccion",
                column: "MaterialID",
                principalTable: "Materiales",
                principalColumn: "MaterialID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialProductos_Productos_ProductoID",
                table: "MaterialProductos",
                column: "ProductoID",
                principalTable: "Productos",
                principalColumn: "ProductoID");

            migrationBuilder.AddForeignKey(
                name: "FK_OrdenesProduccion_Productos_ProductoID",
                table: "OrdenesProduccion",
                column: "ProductoID",
                principalTable: "Productos",
                principalColumn: "ProductoID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
