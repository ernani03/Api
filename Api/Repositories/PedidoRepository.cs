using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly AppDbContext _context;

        public PedidoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Pedido>> GetAllAsync()
        {
            return await _context.Pedidos.ToListAsync();
        }

        public async Task<Pedido?> GetByIdAsync(int id)
        {
            return await _context.Pedidos.FindAsync(id);
        }

        public async Task AddAsync(Pedido pedido)
        {
            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Pedido pedido)
        {
            _context.Entry(pedido).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Pedido pedido)
        {
            _context.Pedidos.Remove(pedido);
            await _context.SaveChangesAsync();
        }

        public bool Exists(int id)
        {
            return _context.Clientes.Any(e => e.ID == id);
        }
         
        public async Task<IEnumerable<PedidoDetalle>> GetDetalleByIdPedidoAsync(int id)
        {
            return await _context.PedidosDetalle.AsNoTracking().Where(x => x.IdPedido == id).ToListAsync();
        }

        public async Task AddDetalleAsync(PedidoDetalle pedido)
        {
            _context.PedidosDetalle.Add(pedido);
            await _context.SaveChangesAsync();
        }

        public async Task<PedidoDetalle?> GetDetalleByIdAsync(int id)
        {
            return await _context.PedidosDetalle.FindAsync(id);
        }

        public async Task DeleteDetalleAsync(PedidoDetalle pedido)
        {
            _context.PedidosDetalle.Remove(pedido);
            await _context.SaveChangesAsync();
        }
    }
}
