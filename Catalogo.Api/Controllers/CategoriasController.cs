using Catalogo.Api.Data;
using Catalogo.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Catalogo.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly CatalogoDBContext _context;

        public CategoriasController(CatalogoDBContext context)
        {
            _context = context;
        }

        // AQUI EMPIEZA EL CRUD DE 'Categoria'
        // LISTAR TODAS LAS CATEGORIAS DE LA TABLA: 'Categoria'
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Categoria>>> GetCategorias()
        {
            var categorias = await _context.Categorias
                .AsNoTracking()
                .ToListAsync();

            return Ok(categorias);
        }

        // OBTENER UNA CATEGORIA POR SU ID EN LA TABLA: 'Categoria'
        [HttpGet("{id}")]
        public async Task<ActionResult<Categoria>> GetCategoria(int id)
        {
            var categoria = await _context.Categorias
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCategoria == id);

            if (categoria == null) return NotFound();
            return Ok(categoria);
        }

        // REGISTRAR NUEVA CATEGORIA EN LA TABLA: 'Categoria'
        [HttpPost]
        public async Task<ActionResult<Categoria>> CrearCategoria(Categoria categoria)
        {
            try
            {
                _context.Categorias.Add(categoria);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetCategoria), new { id = categoria.IdCategoria }, categoria);
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo registrar la categoria." });
            }
        }

        // ACTUALIZAR CATEGORIA EXISTENTE EN LA TABLA: 'Categoria'
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarCategoria(int id, Categoria categoria)
        {
            if (id != categoria.IdCategoria) return BadRequest();

            var existe = await _context.Categorias.AnyAsync(c => c.IdCategoria == id);
            if (!existe) return NotFound();

            try
            {
                _context.Entry(categoria).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo actualizar la categoria." });
            }
        }

        // ELIMINAR CATEGORIA DE LA TABLA: 'Categoria'
        [HttpDelete("{id}")]
        public async Task<IActionResult> BorrarCategoria(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null) return NotFound();

            try
            {
                _context.Categorias.Remove(categoria);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se puede eliminar la categoria porque tiene productos asociados." });
            }
        }
    }
}
