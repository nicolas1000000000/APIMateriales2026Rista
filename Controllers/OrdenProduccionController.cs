
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APIMateriales2026Rista.Models;

namespace APIMateriales2026Rista.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdenProduccionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrdenProduccionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: api/OrdenProduccion
        [HttpPost]
        public async Task<ActionResult> CrearOrden([FromBody] OrdenProduccion request)
        {
            //  Validar cantidad
            if (request.Cantidad <= 0)
                return BadRequest("La cantidad debe ser mayor a cero.");

            // Buscar producto
            var producto = await _context.Productos
                .FirstOrDefaultAsync(p => p.ProductoID == request.ProductoID);

            if (producto == null)
                return NotFound("Producto inexistente.");

            //  Consultar composición del producto
            var composicion = await _context.MaterialProductos
                .Include(mp => mp.Material)
                .Where(mp => mp.ProductoID == request.ProductoID)
                .ToListAsync();

            if (!composicion.Any())
                return BadRequest("El producto no tiene materiales cargados.");

            //  Crear cabecera de la orden
            var orden = new OrdenProduccion
            {
                ProductoID = request.ProductoID,
                Cantidad = request.Cantidad,
                FechaFabricacion = request.FechaFabricacion,
                FechaCreacion = DateTime.Now,
                Estado = "Pendiente",
                NumeroOrden = "",
                CostoTotal = 0
            };

            //  Recorrer los materiales de la composición
            foreach (var item in composicion)
            {
                if (item.Material == null)
                    return BadRequest("Existe un material inexistente en la composición.");

                decimal cantidadNecesaria =
                    item.Cantidad * request.Cantidad;

                decimal subtotal =
                    cantidadNecesaria * item.PrecioCostoUnitario;

                // Crear detalle de producción
                var detalle = new DetalleOrdenProduccion
                {
                    MaterialID = item.MaterialID,
                    DescripcionMaterial = item.Material.Descripcion,
                    CantidadPorUnidad = item.Cantidad,
                    CantidadNecesaria = cantidadNecesaria,
                    PrecioUnitario = item.PrecioCostoUnitario,
                    Subtotal = subtotal
                };

                orden.Detalles.Add(detalle);

                orden.CostoTotal += subtotal;
            }

            //  Guardar orden y detalles
            _context.OrdenesProduccion.Add(orden);

            await _context.SaveChangesAsync();

            //  Generar número de orden
            orden.NumeroOrden = "OP-" + orden.OrdenProduccionID.ToString("D6");

            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Orden de producción generada correctamente.",
                orden.OrdenProduccionID,
                orden.NumeroOrden,
                Producto = producto.Descripcion,
                orden.Cantidad,
                orden.FechaFabricacion,
                orden.Estado,
                orden.CostoTotal,
                Detalles = orden.Detalles.Select(d => new
                {
                    d.MaterialID,
                    d.DescripcionMaterial,
                    d.CantidadPorUnidad,
                    d.CantidadNecesaria,
                    d.PrecioUnitario,
                    d.Subtotal
                })
            });
        }

        // GET: api/OrdenProduccion
        [HttpGet]
        public async Task<ActionResult> GetOrdenes()
        {
            var ordenes = await _context.OrdenesProduccion
                .AsNoTracking()
                .Include(o => o.Producto)
                .OrderByDescending(o => o.FechaCreacion)
                .Select(o => new
                {
                    o.OrdenProduccionID,
                    o.NumeroOrden,
                    Producto = o.Producto!.Descripcion,
                    o.Cantidad,
                    o.FechaFabricacion,
                    o.FechaCreacion,
                    o.Estado,
                    o.CostoTotal
                })
                .ToListAsync();

            return Ok(ordenes);
        }

        // GET: api/OrdenProduccion/1
        [HttpGet("{id}")]
        public async Task<ActionResult> GetOrden(int id)
        {
            var orden = await _context.OrdenesProduccion
                .AsNoTracking()
                .Include(o => o.Producto)
                .Include(o => o.Detalles)
                .Where(o => o.OrdenProduccionID == id)
                .Select(o => new
                {
                    o.OrdenProduccionID,
                    o.NumeroOrden,
                    Producto = o.Producto!.Descripcion,
                    o.Cantidad,
                    o.FechaFabricacion,
                    o.FechaCreacion,
                    o.Estado,
                    o.CostoTotal,
                    Detalles = o.Detalles.Select(d => new
                    {
                        d.MaterialID,
                        d.DescripcionMaterial,
                        d.CantidadPorUnidad,
                        d.CantidadNecesaria,
                        d.PrecioUnitario,
                        d.Subtotal
                    })
                })
                .FirstOrDefaultAsync();

            if (orden == null)
                return NotFound("Orden de producción inexistente.");

            return Ok(orden);
        }
    }
}
