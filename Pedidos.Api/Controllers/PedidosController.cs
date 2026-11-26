using Pedidos.Api.Data;
using Pedidos.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Pedidos.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        private readonly PedidosDBContext _context;

        public PedidosController(PedidosDBContext context)
        {
            _context = context;
        }

        // AQUI EMPIEZA EL CRUD DE 'Pedido'
        // LISTAR TODOS LOS PEDIDOS DE LA TABLA: 'Pedido'
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pedido>>> GetPedidos()
        {
            var pedidos = await _context.Pedidos
                .AsNoTracking()
                .ToListAsync();

            return Ok(pedidos);
        }

        // OBTENER UN PEDIDO POR SU ID EN LA TABLA: 'Pedido'
        [HttpGet("{id}")]
        public async Task<ActionResult<Pedido>> GetPedido(int id)
        {
            var pedido = await _context.Pedidos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IdPedido == id);

            if (pedido == null) return NotFound();
            return Ok(pedido);
        }

        // REGISTRAR NUEVO PEDIDO EN LA TABLA: 'Pedido'
        // EL 'Total' SE INICIA EN CERO Y SE CALCULA AL AGREGAR DETALLES
        [HttpPost]
        public async Task<ActionResult<Pedido>> CrearPedido(Pedido pedido)
        {
            var clienteExiste = await _context.Clientes.AnyAsync(c => c.IdCliente == pedido.IdCliente);
            if (!clienteExiste)
            {
                return BadRequest(new { mensaje = "El 'IdCliente' no existe." });
            }

            pedido.Total = 0;
            if (pedido.Fecha == default) pedido.Fecha = DateTime.Now;
            if (string.IsNullOrWhiteSpace(pedido.Estado)) pedido.Estado = "PENDIENTE";

            try
            {
                _context.Pedidos.Add(pedido);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetPedido), new { id = pedido.IdPedido }, pedido);
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo registrar el pedido." });
            }
        }

        // ACTUALIZAR PEDIDO EXISTENTE EN LA TABLA: 'Pedido'
        // EL 'Total' SE RECALCULA DESDE LA TABLA: 'DetallePedido'
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarPedido(int id, Pedido pedido)
        {
            if (id != pedido.IdPedido) return BadRequest();

            var existe = await _context.Pedidos.AnyAsync(p => p.IdPedido == id);
            if (!existe) return NotFound();

            var clienteExiste = await _context.Clientes.AnyAsync(c => c.IdCliente == pedido.IdCliente);
            if (!clienteExiste)
            {
                return BadRequest(new { mensaje = "El 'IdCliente' no existe." });
            }

            if (pedido.Fecha == default) pedido.Fecha = DateTime.Now;
            if (string.IsNullOrWhiteSpace(pedido.Estado)) pedido.Estado = "PENDIENTE";

            pedido.Total = await _context.DetallesPedido
                .Where(d => d.IdPedido == id)
                .SumAsync(d => d.Subtotal ?? 0);

            try
            {
                _context.Entry(pedido).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo actualizar el pedido." });
            }
        }

        // ELIMINAR PEDIDO DE LA TABLA: 'Pedido'
        // SI TIENE DETALLES ASOCIADOS, SQL SERVER RECHAZA LA OPERACION
        [HttpDelete("{id}")]
        public async Task<IActionResult> BorrarPedido(int id)
        {
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido == null) return NotFound();

            try
            {
                _context.Pedidos.Remove(pedido);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se puede eliminar el pedido porque tiene detalles asociados. Elimine primero los detalles." });
            }
        }
    }
}
