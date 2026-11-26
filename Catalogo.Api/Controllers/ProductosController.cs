using Catalogo.Api.Data;
using Catalogo.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Catalogo.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly CatalogoDBContext _context;

        public ProductosController(CatalogoDBContext context)
        {
            _context = context;
        }

        // AQUI EMPIEZA EL CRUD DE 'Producto'
        // LISTAR TODOS LOS PRODUCTOS DE LA TABLA: 'Producto'
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
        {
            var productos = await _context.Productos
                .AsNoTracking()
                .ToListAsync();

            return Ok(productos);
        }

        // OBTENER UN PRODUCTO POR SU ID EN LA TABLA: 'Producto'
        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetProducto(int id)
        {
            var producto = await _context.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IdProducto == id);

            if (producto == null) return NotFound();
            return Ok(producto);
        }

        // REGISTRAR NUEVO PRODUCTO EN LA TABLA: 'Producto'
        [HttpPost]
        public async Task<ActionResult<Producto>> CrearProducto(Producto producto)
        {
            try
            {
                _context.Productos.Add(producto);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetProducto), new { id = producto.IdProducto }, producto);
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo registrar el producto. Verifique 'IdCategoria', 'IdMarca' y que el 'SKU' no exista." });
            }
        }

        // ACTUALIZAR PRODUCTO EXISTENTE EN LA TABLA: 'Producto'
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarProducto(int id, Producto producto)
        {
            if (id != producto.IdProducto) return BadRequest();

            var existe = await _context.Productos.AnyAsync(p => p.IdProducto == id);
            if (!existe) return NotFound();

            try
            {
                _context.Entry(producto).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo actualizar el producto. Verifique 'IdCategoria', 'IdMarca' y que el 'SKU' no exista." });
            }
        }

        // ELIMINAR PRODUCTO DE LA TABLA: 'Producto'
        [HttpDelete("{id}")]
        public async Task<IActionResult> BorrarProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();

            try
            {
                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se puede eliminar el producto porque tiene registros asociados en inventario o pedidos." });
            }
        }
    }
}
