using Inventario.Api.Data;
using Inventario.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventario.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BodegasController : ControllerBase
    {
        private readonly InventarioDBContext _context;

        public BodegasController(InventarioDBContext context)
        {
            _context = context;
        }

        // AQUI EMPIEZA EL CRUD DE 'Bodega'
        // LISTAR TODAS LAS BODEGAS DE LA TABLA: 'Bodega'
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bodega>>> GetBodegas()
        {
            var bodegas = await _context.Bodegas
                .AsNoTracking()
                .ToListAsync();

            return Ok(bodegas);
        }

        // OBTENER UNA BODEGA POR SU ID EN LA TABLA: 'Bodega'
        [HttpGet("{id}")]
        public async Task<ActionResult<Bodega>> GetBodega(int id)
        {
            var bodega = await _context.Bodegas
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.IdBodega == id);

            if (bodega == null) return NotFound();
            return Ok(bodega);
        }

        // REGISTRAR NUEVA BODEGA EN LA TABLA: 'Bodega'
        [HttpPost]
        public async Task<ActionResult<Bodega>> CrearBodega(Bodega bodega)
        {
            try
            {
                _context.Bodegas.Add(bodega);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetBodega), new { id = bodega.IdBodega }, bodega);
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo registrar la bodega." });
            }
        }

        // ACTUALIZAR BODEGA EXISTENTE EN LA TABLA: 'Bodega'
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarBodega(int id, Bodega bodega)
        {
            if (id != bodega.IdBodega) return BadRequest();

            var existe = await _context.Bodegas.AnyAsync(b => b.IdBodega == id);
            if (!existe) return NotFound();

            try
            {
                _context.Entry(bodega).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo actualizar la bodega." });
            }
        }

        // ELIMINAR BODEGA DE LA TABLA: 'Bodega'
        [HttpDelete("{id}")]
        public async Task<IActionResult> BorrarBodega(int id)
        {
            var bodega = await _context.Bodegas.FindAsync(id);
            if (bodega == null) return NotFound();

            try
            {
                _context.Bodegas.Remove(bodega);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se puede eliminar la bodega porque tiene existencias, movimientos o reservas asociadas." });
            }
        }
    }
}
