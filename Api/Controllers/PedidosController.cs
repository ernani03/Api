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
        private readonly IPedidoService _pedidoService;

        public PedidosController(IPedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        // GET: api/Pedidos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pedido>>> GetPedidos()
        {
            var pedido = await _pedidoService.GetAllPedidosAsync();
            return Ok(pedido);
        }

        // GET: api/Pedidos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Pedido>> GetPedido(int id)
        {
            var Pedido = await _pedidoService.GetPedidoByIdAsync(id);

            if (Pedido == null)
            {
                return NotFound();
            }

            return Pedido;
        }

        // PUT: api/Pedidos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPedido(int id, Pedido Pedido)
        {
            if (id != Pedido.ID)
            {
                return BadRequest();
            }

            try
            {
                await _pedidoService.UpdatePedidoAsync(Pedido);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_pedidoService.PedidoExists(id))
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
        public async Task<ActionResult<Pedido>> PostPedido(CreatePedidoDto pedido)
        {
            Pedido pedidoEntity = new Pedido
            {
                IdCliente = pedido.IdCliente,
                Total = pedido.Total,
            };

            var newCliente = await _pedidoService.CreatePedidoAsync(pedidoEntity);

            return CreatedAtAction(nameof(GetPedido), new { id = newCliente.ID }, newCliente);
        }

        // DELETE: api/Pedidos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePedido(int id)
        {
            var Pedido = await _pedidoService.GetPedidoByIdAsync(id);
            if (Pedido == null)
            {
                return NotFound();
            }

            await _pedidoService.DeletePedidoAsync(id);

            return NoContent();
        }

        // GET: api/Pedidos/PedidosDetalle/5
        [HttpGet("PedidosDetalle/{idPedido}")]
        public async Task<ActionResult<IEnumerable<PedidoDetalle>>> GetPedidoDetallePorId(int idPedido)
        {
            var Pedido = await _pedidoService.GetPedidoDetallesByIdPedidoAsync(idPedido);

            if (Pedido == null || !Pedido.Any())
            {
                return NotFound();
            }

            return Ok(Pedido);
        }

        // POST: api/Pedidos/PedidosDetalle
        [HttpPost("PedidosDetalle")]
        public async Task<ActionResult<Pedido>> PostPedidoDetalle(PedidoDetalleDto pedido)
        {
            PedidoDetalle pedidoEntity = new PedidoDetalle
            {
                IdPedido = pedido.IdPedido,
                IdProducto = pedido.IdProducto,
                Cantidad = pedido.Cantidad,
                Precio = pedido.Precio
            };

            var newCliente = await _pedidoService.CreatePedidoDetalleAsync(pedidoEntity);

            return CreatedAtAction(nameof(GetPedido), new { id = newCliente.ID }, newCliente);
        }

        // DELETE: api/Pedidos/5
        [HttpDelete("PedidosDetalle/{id}")]
        public async Task<IActionResult> DeletePedidoDetalle(int id)
        {
            var Pedido = await _pedidoService.GetPedidoDetalleByIdAsync(id);
            if (Pedido == null)
            {
                return NotFound();
            }

            await _pedidoService.DeletePedidoDetalleAsync(id);

            return NoContent();
        }
    }
}
