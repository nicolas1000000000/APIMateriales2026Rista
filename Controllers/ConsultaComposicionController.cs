
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APIMateriales2026Rista.Models;

namespace APIMateriales2026Rista.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsultaComposicionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ConsultaComposicionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/ConsultaComposicion/Productos
       [HttpGet("Productos")]
public async Task<ActionResult> GetProductos()
{
    var productos = await _context.Productos
        .AsNoTracking()
        .OrderBy(p => p.Descripcion)
        .Select(p => new
        {
            p.ProductoID,
            p.Descripcion
        })
        .ToListAsync();

    return Ok(productos);
}

        // GET: api/ConsultaComposicion/Producto/1
        [HttpGet("Producto/{productoId}")]
        public async Task<ActionResult> GetComposicion(int productoId)
        {
            var productoExiste = await _context.Productos
                .AnyAsync(p => p.ProductoID == productoId);

            if (!productoExiste)
                return NotFound("Producto inexistente.");

            var materiales = await _context.MaterialProductos
                .AsNoTracking()
                .Include(x => x.Material)
                .Where(x => x.ProductoID == productoId)
                .Select(x => new
                {
                    x.MaterialProductoID,
                    x.MaterialID,
                    Material = x.Material!.Descripcion,
                    x.Cantidad,
                    PrecioUnitario = x.PrecioCostoUnitario,
                    PrecioTotal = x.Subtotal
                })
                .ToListAsync();

            return Ok(materiales);
        }
    }
}
