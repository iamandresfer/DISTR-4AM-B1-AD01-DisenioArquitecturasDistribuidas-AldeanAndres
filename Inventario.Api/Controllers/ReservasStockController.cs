using Inventario.Api.Data;
using Inventario.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventario.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservasStockController : ControllerBase
    {
        private readonly InventarioDBContext _context;

        public ReservasStockController(InventarioDBContext context)
        {
            _context = context;
        }

        // AQUI EMPIEZA EL CRUD DE 'ReservaStock'
        // LISTAR TODAS LAS RESERVAS DE LA TABLA: 'ReservaStock'
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReservaStock>>> GetReservas()
        {
            var reservas = await _context.ReservasStock
                .AsNoTracking()
                .ToListAsync();

            return Ok(reservas);
        }

        // OBTENER UNA RESERVA POR SU ID EN LA TABLA: 'ReservaStock'
        [HttpGet("{id}")]
        public async Task<ActionResult<ReservaStock>> GetReserva(int id)
        {
            var reserva = await _context.ReservasStock
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.IdReserva == id);

            if (reserva == null) return NotFound();
            return Ok(reserva);
        }

        // REGISTRAR NUEVA RESERVA EN LA TABLA: 'ReservaStock'
        [HttpPost]
        public async Task<ActionResult<ReservaStock>> CrearReserva(ReservaStock reserva)
        {
            try
            {
                if (reserva.FechaCreacion == default) reserva.FechaCreacion = DateTime.Now;
                if (string.IsNullOrWhiteSpace(reserva.Estado)) reserva.Estado = "RESERVADO";

                _context.ReservasStock.Add(reserva);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetReserva), new { id = reserva.IdReserva }, reserva);
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo registrar la reserva. Verifique 'IdBodega'." });
            }
        }

        // ACTUALIZAR RESERVA EXISTENTE EN LA TABLA: 'ReservaStock'
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarReserva(int id, ReservaStock reserva)
        {
            if (id != reserva.IdReserva) return BadRequest();

            var existe = await _context.ReservasStock.AnyAsync(r => r.IdReserva == id);
            if (!existe) return NotFound();

            try
            {
                if (reserva.FechaCreacion == default) reserva.FechaCreacion = DateTime.Now;
                if (string.IsNullOrWhiteSpace(reserva.Estado)) reserva.Estado = "RESERVADO";

                _context.Entry(reserva).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo actualizar la reserva. Verifique 'IdBodega'." });
            }
        }

        // ELIMINAR RESERVA DE LA TABLA: 'ReservaStock'
        [HttpDelete("{id}")]
        public async Task<IActionResult> BorrarReserva(int id)
        {
            var reserva = await _context.ReservasStock.FindAsync(id);
            if (reserva == null) return NotFound();

            try
            {
                _context.ReservasStock.Remove(reserva);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo eliminar la reserva." });
            }
        }
    }
}
