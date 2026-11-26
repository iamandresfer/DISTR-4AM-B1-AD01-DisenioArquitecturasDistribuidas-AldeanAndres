using Pedidos.Api.Data;
using Pedidos.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Pedidos.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly PedidosDBContext _context;

        public ClientesController(PedidosDBContext context)
        {
            _context = context;
        }

        // AQUI EMPIEZA EL CRUD DE 'Cliente'
        // LISTAR TODOS LOS CLIENTES DE LA TABLA: 'Cliente'
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
        {
            var clientes = await _context.Clientes
                .AsNoTracking()
                .ToListAsync();

            return Ok(clientes);
        }

        // OBTENER UN CLIENTE POR SU ID EN LA TABLA: 'Cliente'
        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> GetCliente(int id)
        {
            var cliente = await _context.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null) return NotFound();
            return Ok(cliente);
        }

        // REGISTRAR NUEVO CLIENTE EN LA TABLA: 'Cliente'
        [HttpPost]
        public async Task<ActionResult<Cliente>> CrearCliente(Cliente cliente)
        {
            try
            {
                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetCliente), new { id = cliente.IdCliente }, cliente);
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo registrar el cliente. Verifique que la 'Cedula' no exista." });
            }
        }

        // ACTUALIZAR CLIENTE EXISTENTE EN LA TABLA: 'Cliente'
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarCliente(int id, Cliente cliente)
        {
            if (id != cliente.IdCliente) return BadRequest();

            var existe = await _context.Clientes.AnyAsync(c => c.IdCliente == id);
            if (!existe) return NotFound();

            try
            {
                _context.Entry(cliente).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se pudo actualizar el cliente. Verifique que la 'Cedula' no exista." });
            }
        }

        // ELIMINAR CLIENTE DE LA TABLA: 'Cliente'
        [HttpDelete("{id}")]
        public async Task<IActionResult> BorrarCliente(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            try
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { mensaje = "No se puede eliminar el cliente porque tiene pedidos asociados." });
            }
        }
    }
}
