using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APIMateriales2026Rista.Models;

namespace APIMateriales2026Rista.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaterialesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MaterialesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Materiales
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Material>>> GetMateriales()
        {
            return await _context.Materiales.ToListAsync();
        }

        // GET: api/Materiales/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Material>> GetMaterial(int id)
        {
            var material = await _context.Materiales.FindAsync(id);

            if (material == null)
            {
                return NotFound();
            }

            return material;
        }



        // PUT: api/Materiales/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
       // PUT: api/Materiales/5
// PUT: api/Materiales/5
[HttpPut("{id}")]
public async Task<IActionResult> PutMaterial(int id, Material material)
{
    if (id != material.MaterialID)
    {
        return BadRequest("El ID no coincide.");
    }

    if (string.IsNullOrWhiteSpace(material.Descripcion))
    {
        return BadRequest("La descripción es obligatoria.");
    }

    if (material.PrecioCosto <= 0)
    {
        return BadRequest("El precio de costo debe ser mayor que cero.");
    }

    var materialExistente = await _context.Materiales.FindAsync(id);

    if (materialExistente == null)
    {
        return NotFound("Material inexistente.");
    }

    await using var transaccion =
        await _context.Database.BeginTransactionAsync();

    try
    {
        // Actualizar material
        materialExistente.Descripcion = material.Descripcion;
        materialExistente.PrecioCosto = material.PrecioCosto;

        await _context.SaveChangesAsync();

        // Buscar composiciones que utilizan este material
        var composiciones = await _context.MaterialProductos
            .Where(mp => mp.MaterialID == id)
            .ToListAsync();

        // Actualizar precio y subtotal
        foreach (var composicion in composiciones)
        {
            composicion.PrecioCostoUnitario = materialExistente.PrecioCosto;

            composicion.Subtotal = composicion.Cantidad * composicion.PrecioCostoUnitario;
        }

        await _context.SaveChangesAsync();

        // Obtener productos afectados
        var productosIDs = composiciones
            .Select(mp => mp.ProductoID)
            .Distinct()
            .ToList();

        // Recalcular costo total de cada producto
        foreach (var productoID in productosIDs)
        {
            var producto = await _context.Productos.FindAsync(productoID);

            if (producto != null)
            {
                producto.CostoTotal = await _context.MaterialProductos
                    .Where(mp => mp.ProductoID == productoID)
                    .Select(mp => (decimal?)mp.Subtotal)
                    .SumAsync() ?? 0m;
            }
        }

        await _context.SaveChangesAsync();

        await transaccion.CommitAsync();

        return NoContent();
    }
    catch (Exception)
    {
        await transaccion.RollbackAsync();

        return StatusCode(500,
            "Error al actualizar el material y sus composiciones.");
    }
}


        // POST: api/Materiales
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
[HttpPost]
public async Task<ActionResult<Material>> PostMaterial(Material material)
{
    if (string.IsNullOrWhiteSpace(material.Descripcion))
    {
        return BadRequest("La descripción es obligatoria.");
    }

    if (material.PrecioCosto <= 0)
    {
        return BadRequest("El precio de costo debe ser mayor que cero.");
    }

    _context.Materiales.Add(material);

    await _context.SaveChangesAsync();

    return CreatedAtAction(nameof(GetMaterial),
        new { id = material.MaterialID }, material);
}
              


    // DELETE: api/Materiales/5
[HttpDelete("{id}")]
public async Task<IActionResult> DeleteMaterial(int id)
{
    var material = await _context.Materiales.FindAsync(id);

    if (material == null)
    {
        return NotFound();
    }

    // Verificar si el material está utilizado en alguna composición
    var materialUtilizado = await _context.MaterialProductos
        .AnyAsync(mp => mp.MaterialID == id);

    if (materialUtilizado)
    {
        return Conflict(
            "No se puede eliminar el material porque está utilizado en la composición de uno o más productos."
        );
    }

    _context.Materiales.Remove(material);

    await _context.SaveChangesAsync();

    return NoContent();
}
    }
}
