using Api.Models;

namespace Api.Repositories
{
    public interface IPedidoRepository
    {
        Task<IEnumerable<Pedido>> GetAllAsync();
        Task<Pedido?> GetByIdAsync(int id);
        Task AddAsync(Pedido pedido);
        Task UpdateAsync(Pedido pedido);
        Task DeleteAsync(Pedido pedido);
        bool Exists(int id);
        Task<IEnumerable<PedidoDetalle>> GetDetalleByIdPedidoAsync(int id);
        Task AddDetalleAsync(PedidoDetalle pedido);
        Task<PedidoDetalle?> GetDetalleByIdAsync(int id);
        Task DeleteDetalleAsync(PedidoDetalle pedido);
    }
}
