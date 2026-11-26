using Inventario.Api.Data;
using Inventario.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventario.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExistenciasController : ControllerBase
    {
        private readonly InventarioDBContext _context;

        public ExistenciasController(InventarioDBContext context)
        {
            _context = context;
        }

        // AQUI EMPIEZA EL CRUD DE 'Existencia'
        // LISTAR TODAS LAS EXISTENCIAS DE LA TABLA: 'Existencia'
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Existencia>>> GetExistencias()
        {
            var existencias = await _context.Existencias
                .AsNoTracking()
                .ToListAsync();

            return Ok(existencias);
        }

        // OBTENER UNA EXISTENCIA POR SU ID EN LA TABLA: 'Existencia'
        [HttpGet("{id}")]
        public async Task<ActionResult<Existencia>> GetExistencia(int id)
        {
            var existencia = await _context.Existencias
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.IdExistencia == id);

            if (existencia == null) return NotFound();
            return Ok(existencia);
        }

        // REGISTRAR NUEVA EXISTENCIA EN LA TABLA: 'Existencia'
        [HttpPost]
        public async Task<ActionResult<Existencia>> CrearExistencia(Existencia existencia)
        {
            try
            {
                _context.Existencias.Add(existencia);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetExistencia), new { id = existencia.IdExistencia }, existencia);
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo registrar la existencia. Verifique 'IdBodega' y que no exista otra existencia para el mismo 'IdProducto' y 'IdBodega'." });
            }
        }

        // ACTUALIZAR EXISTENCIA EXISTENTE EN LA TABLA: 'Existencia'
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarExistencia(int id, Existencia existencia)
        {
            if (id != existencia.IdExistencia) return BadRequest();

            var existe = await _context.Existencias.AnyAsync(e => e.IdExistencia == id);
            if (!existe) return NotFound();

            try
            {
                _context.Entry(existencia).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo actualizar la existencia. Verifique 'IdBodega' y que no exista otra existencia para el mismo 'IdProducto' y 'IdBodega'." });
            }
        }

        // ELIMINAR EXISTENCIA DE LA TABLA: 'Existencia'
        [HttpDelete("{id}")]
        public async Task<IActionResult> BorrarExistencia(int id)
        {
            var existencia = await _context.Existencias.FindAsync(id);
            if (existencia == null) return NotFound();

            try
            {
                _context.Existencias.Remove(existencia);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo eliminar la existencia." });
            }
        }
    }
}
