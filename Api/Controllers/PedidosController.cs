using Api.Models;
using Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        private readonly IClienteService _clienteService;

        public PedidosController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        // GET: api/Pedidos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
        {
            var clientes = await _clienteService.GetAllClientesAsync();
            return Ok(clientes);
        }

        // GET: api/Pedidos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> GetCliente(int id)
        {
            var cliente = await _clienteService.GetClienteByIdAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            return cliente;
        }

        // PUT: api/Pedidos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCliente(int id, Cliente cliente)
        {
            if (id != cliente.ID)
            {
                return BadRequest();
            }

            try
            {
                await _clienteService.UpdateClienteAsync(cliente);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_clienteService.ClienteExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Pedidos
        [HttpPost]
        public async Task<ActionResult<Cliente>> PostCliente(CreateClienteDto cliente)
        {
            Cliente clienteEntity = new Cliente
            {
                Nombre = cliente.Nombre,
                Apellido = cliente.Apellido,
                TipoDocumento = cliente.TipoDocumento,
                Documento = cliente.Documento
            };

            var newCliente = await _clienteService.CreateClienteAsync(clienteEntity);

            return CreatedAtAction(nameof(GetCliente), new { id = newCliente.ID }, newCliente);
        }

        // DELETE: api/Pedidos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCliente(int id)
        {
            var cliente = await _clienteService.GetClienteByIdAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }

            await _clienteService.DeleteClienteAsync(id);

            return NoContent();
        }
    }
}
