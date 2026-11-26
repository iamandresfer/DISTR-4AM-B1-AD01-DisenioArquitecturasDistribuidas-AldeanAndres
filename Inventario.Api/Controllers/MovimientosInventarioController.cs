using Inventario.Api.Data;
using Inventario.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventario.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovimientosInventarioController : ControllerBase
    {
        private readonly InventarioDBContext _context;

        public MovimientosInventarioController(InventarioDBContext context)
        {
            _context = context;
        }

        // AQUI EMPIEZA EL CRUD DE 'MovimientoInventario'
        // LISTAR TODOS LOS MOVIMIENTOS DE LA TABLA: 'MovimientoInventario'
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovimientoInventario>>> GetMovimientos()
        {
            var movimientos = await _context.MovimientosInventario
                .AsNoTracking()
                .ToListAsync();

            return Ok(movimientos);
        }

        // OBTENER UN MOVIMIENTO POR SU ID EN LA TABLA: 'MovimientoInventario'
        [HttpGet("{id}")]
        public async Task<ActionResult<MovimientoInventario>> GetMovimiento(int id)
        {
            var movimiento = await _context.MovimientosInventario
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.IdMovimiento == id);

            if (movimiento == null) return NotFound();
            return Ok(movimiento);
        }

        // REGISTRAR NUEVO MOVIMIENTO EN LA TABLA: 'MovimientoInventario'
        [HttpPost]
        public async Task<ActionResult<MovimientoInventario>> CrearMovimiento(MovimientoInventario movimiento)
        {
            try
            {
                if (movimiento.Fecha == default) movimiento.Fecha = DateTime.Now;

                _context.MovimientosInventario.Add(movimiento);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetMovimiento), new { id = movimiento.IdMovimiento }, movimiento);
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo registrar el movimiento. Verifique 'IdBodega'." });
            }
        }

        // ACTUALIZAR MOVIMIENTO EXISTENTE EN LA TABLA: 'MovimientoInventario'
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarMovimiento(int id, MovimientoInventario movimiento)
        {
            if (id != movimiento.IdMovimiento) return BadRequest();

            var existe = await _context.MovimientosInventario.AnyAsync(m => m.IdMovimiento == id);
            if (!existe) return NotFound();

            try
            {
                if (movimiento.Fecha == default) movimiento.Fecha = DateTime.Now;

                _context.Entry(movimiento).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo actualizar el movimiento. Verifique 'IdBodega'." });
            }
        }

        // ELIMINAR MOVIMIENTO DE LA TABLA: 'MovimientoInventario'
        [HttpDelete("{id}")]
        public async Task<IActionResult> BorrarMovimiento(int id)
        {
            var movimiento = await _context.MovimientosInventario.FindAsync(id);
            if (movimiento == null) return NotFound();

            try
            {
                _context.MovimientosInventario.Remove(movimiento);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo eliminar el movimiento." });
            }
        }
    }
}
