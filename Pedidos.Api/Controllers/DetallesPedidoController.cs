using Pedidos.Api.Data;
using Pedidos.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Pedidos.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DetallesPedidoController : ControllerBase
    {
        private readonly PedidosDBContext _context;

        public DetallesPedidoController(PedidosDBContext context)
        {
            _context = context;
        }

        // AQUI EMPIEZA EL CRUD DE 'DetallePedido'
        // LISTAR TODOS LOS DETALLES DE LA TABLA: 'DetallePedido'
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DetallePedido>>> GetDetalles()
        {
            var detalles = await _context.DetallesPedido
                .AsNoTracking()
                .ToListAsync();

            return Ok(detalles);
        }

        // OBTENER UN DETALLE POR SU ID EN LA TABLA: 'DetallePedido'
        [HttpGet("{id}")]
        public async Task<ActionResult<DetallePedido>> GetDetalle(int id)
        {
            var detalle = await _context.DetallesPedido
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.IdDetalle == id);

            if (detalle == null) return NotFound();
            return Ok(detalle);
        }

        // REGISTRAR NUEVO DETALLE EN LA TABLA: 'DetallePedido'
        // EL 'Subtotal' ES CALCULADO POR LA BASE DE DATOS Y LUEGO SE RECALCULA EL 'Total' DEL PEDIDO
        [HttpPost]
        public async Task<ActionResult<DetallePedido>> CrearDetalle(DetallePedido detalle)
        {
            var pedidoExiste = await _context.Pedidos.AnyAsync(p => p.IdPedido == detalle.IdPedido);
            if (!pedidoExiste)
            {
                return BadRequest(new { mensaje = "El 'IdPedido' no existe." });
            }

            try
            {
                _context.DetallesPedido.Add(detalle);
                await _context.SaveChangesAsync();

                await RecalcularTotalPedido(detalle.IdPedido);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetDetalle), new { id = detalle.IdDetalle }, detalle);
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo registrar el detalle del pedido." });
            }
        }

        // ACTUALIZAR DETALLE EXISTENTE EN LA TABLA: 'DetallePedido'
        // EL 'Subtotal' ES RECALCULADO POR LA BASE DE DATOS Y LUEGO SE RECALCULA EL 'Total' DEL PEDIDO
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarDetalle(int id, DetallePedido detalle)
        {
            if (id != detalle.IdDetalle) return BadRequest();

            var detalleAnterior = await _context.DetallesPedido
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.IdDetalle == id);

            if (detalleAnterior == null) return NotFound();

            var pedidoExiste = await _context.Pedidos.AnyAsync(p => p.IdPedido == detalle.IdPedido);
            if (!pedidoExiste)
            {
                return BadRequest(new { mensaje = "El 'IdPedido' no existe." });
            }

            try
            {
                _context.Entry(detalle).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                if (detalleAnterior.IdPedido != detalle.IdPedido)
                {
                    await RecalcularTotalPedido(detalleAnterior.IdPedido);
                }

                await RecalcularTotalPedido(detalle.IdPedido);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo actualizar el detalle del pedido." });
            }
        }

        // ELIMINAR DETALLE DE LA TABLA: 'DetallePedido'
        // RECALCULA EL 'Total' DEL PEDIDO AFECTADO
        [HttpDelete("{id}")]
        public async Task<IActionResult> BorrarDetalle(int id)
        {
            var detalle = await _context.DetallesPedido.FindAsync(id);
            if (detalle == null) return NotFound();

            var idPedido = detalle.IdPedido;

            try
            {
                _context.DetallesPedido.Remove(detalle);
                await _context.SaveChangesAsync();

                await RecalcularTotalPedido(idPedido);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo eliminar el detalle del pedido." });
            }
        }

        // RECALCULAR EL 'Total' DEL PEDIDO SUMANDO LOS 'Subtotal' DE 'DetallePedido'
        private async Task RecalcularTotalPedido(int idPedido)
        {
            var total = await _context.DetallesPedido
                .Where(d => d.IdPedido == idPedido)
                .SumAsync(d => d.Subtotal ?? 0);

            var pedido = await _context.Pedidos.FindAsync(idPedido);
            if (pedido != null)
            {
                pedido.Total = total;
            }
        }
    }
}
