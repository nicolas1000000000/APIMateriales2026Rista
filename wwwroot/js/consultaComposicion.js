
const API_URL = "http://localhost:5002/api";

let materialesComposicion = [];


// CARGAR PRODUCTOS EN EL SELECT
async function CargarProductos() {

    try {

        const respuesta = await fetch(
            `${API_URL}/ConsultaComposicion/Productos`
        );

        if (!respuesta.ok) {
            throw new Error("Error al obtener productos");
        }

        const productos = await respuesta.json();

        const select = document.getElementById("ProductoID");

        select.innerHTML = `
            <option value="">SELECCIONE UN PRODUCTO</option>
        `;

        productos.forEach(producto => {

            select.innerHTML +=
                `<option value="${producto.productoID}">
                    ${producto.descripcion}
                </option>`;
        });

    } catch (error) {

        console.error("Error al cargar productos:", error);

    }
}


// CARGAR COMPOSICIÓN DEL PRODUCTO
async function CargarComposicion() {

    const productoID = parseInt(
        document.getElementById("ProductoID").value
    );

    const tbody = document.getElementById("tbodyMateriales");

    tbody.innerHTML = "";

    materialesComposicion = [];

    document.getElementById("totalCostoProducto").value = "$ 0.00";

    if (!productoID) return;

    try {

        const respuesta = await fetch(
            `${API_URL}/ConsultaComposicion/Producto/${productoID}`
        );

        if (!respuesta.ok) {
            throw new Error("Error al obtener la composición del producto");
        }

        materialesComposicion = await respuesta.json();

        CalcularTotales();

    } catch (error) {

        console.error("Error al cargar composición:", error);

    }
}


// CALCULAR CANTIDADES Y COSTOS
function CalcularTotales() {

    const cantidadProductos = Number(document.getElementById("cantidadProductos").value);

    const tbody = document.getElementById("tbodyMateriales");

    tbody.innerHTML = "";

    let totalGeneral = 0;

    if (!Number.isFinite(cantidadProductos) || cantidadProductos <= 0) {

        document.getElementById("totalCostoProducto").value = "$ 0.00";

        return;
    }

    materialesComposicion.forEach(material => {

        const cantidad = Number(material.cantidad);

        const precioUnitario = Number(material.precioUnitario);

        // Precio total para un producto
        const precioTotal = cantidad * precioUnitario;

        // Cantidad necesaria para fabricar
        const cantidadUtilizar = cantidad * cantidadProductos;

        // Costo total del material
        const total = cantidadUtilizar * precioUnitario;

        totalGeneral += total;

        tbody.innerHTML += `
            <tr>

                <td>${material.material}</td>

                <td class="text-center">
                    ${cantidad}
                </td>

                <td class="text-center">
                    $ ${precioUnitario.toFixed(2)}
                </td>

                <td class="text-center">
                    $ ${precioTotal.toFixed(2)}
                </td>

                <td class="text-center">
                    ${cantidadUtilizar}
                </td>

                <td class="text-center">
                    $ ${total.toFixed(2)}
                </td>

            </tr>
        `;

    });

    // Mostrar costo total
    document.getElementById("totalCostoProducto").value =  "$ " + totalGeneral.toFixed(2);

}


// GENERAR ORDEN DE PRODUCCIÓN
async function GenerarOrdenProduccion() {

    // Obtener datos del formulario
    const productoID = Number(document.getElementById("ProductoID").value);

    const cantidad = Number(document.getElementById("cantidadProductos").value);

    const fechaFabricacion = document.getElementById("fechaFabricacion").value;

    // Validar producto
    if (!productoID) {

        alert("Seleccione un producto.");

        return;
    }

    // Validar cantidad
    if (!Number.isInteger(cantidad) || cantidad <= 0) {

        alert("Ingrese una cantidad válida de productos.");

        return;
    }

    // Validar fecha
    if (!fechaFabricacion) {

        alert("Seleccione una fecha de fabricación.");

        return;
    }

    // Preparar datos para enviar al controlador
    const orden = {
        productoID: productoID,
        cantidad: cantidad,
        fechaFabricacion: fechaFabricacion
    };

    try {

        const respuesta = await fetch(
            `${API_URL}/OrdenProduccion`,
            {
                method: "POST",

                headers: {
                    "Content-Type": "application/json"
                },

                body: JSON.stringify(orden)
            }
        );

        const resultado = await respuesta.json().catch(() => ({}));

        if (!respuesta.ok) {

            throw new Error(
                resultado.mensaje || resultado.title ||
                "No se pudo generar la orden de producción."
            );
        }

        // Mostrar resultado
        alert(
            "¡Orden de producción generada correctamente!\n\n" +
            "Número: " + resultado.numeroOrden + "\n" +
            "Producto: " + resultado.producto + "\n" +
            "Cantidad: " + resultado.cantidad + "\n" +
            "Estado: " + resultado.estado + "\n" +
            "Costo total: $ " + Number(resultado.costoTotal).toFixed(2)
        );

    } catch (error) {

        console.error("Error al generar orden:", error);

        alert(error.message);

    }

}


// INICIAR VISTA
document.addEventListener("DOMContentLoaded", function () {

    CargarProductos();

});
