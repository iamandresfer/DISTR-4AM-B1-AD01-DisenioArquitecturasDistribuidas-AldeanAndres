using Catalogo.Api.Data;
using Catalogo.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Catalogo.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarcasController : ControllerBase
    {
        private readonly CatalogoDBContext _context;

        public MarcasController(CatalogoDBContext context)
        {
            _context = context;
        }

        // AQUI EMPIEZA EL CRUD DE 'Marca'
        // LISTAR TODAS LAS MARCAS DE LA TABLA: 'Marca'
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Marca>>> GetMarcas()
        {
            var marcas = await _context.Marcas
                .AsNoTracking()
                .ToListAsync();

            return Ok(marcas);
        }

        // OBTENER UNA MARCA POR SU ID EN LA TABLA: 'Marca'
        [HttpGet("{id}")]
        public async Task<ActionResult<Marca>> GetMarca(int id)
        {
            var marca = await _context.Marcas
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.IdMarca == id);

            if (marca == null) return NotFound();
            return Ok(marca);
        }

        // REGISTRAR NUEVA MARCA EN LA TABLA: 'Marca'
        [HttpPost]
        public async Task<ActionResult<Marca>> CrearMarca(Marca marca)
        {
            try
            {
                _context.Marcas.Add(marca);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetMarca), new { id = marca.IdMarca }, marca);
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo registrar la marca." });
            }
        }

        // ACTUALIZAR MARCA EXISTENTE EN LA TABLA: 'Marca'
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarMarca(int id, Marca marca)
        {
            if (id != marca.IdMarca) return BadRequest();

            var existe = await _context.Marcas.AnyAsync(m => m.IdMarca == id);
            if (!existe) return NotFound();

            try
            {
                _context.Entry(marca).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo actualizar la marca." });
            }
        }

        // ELIMINAR MARCA DE LA TABLA: 'Marca'
        [HttpDelete("{id}")]
        public async Task<IActionResult> BorrarMarca(int id)
        {
            var marca = await _context.Marcas.FindAsync(id);
            if (marca == null) return NotFound();

            try
            {
                _context.Marcas.Remove(marca);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se puede eliminar la marca porque tiene productos asociados." });
            }
        }
    }
}
