using Api.Models;

namespace Api.Services
{
    public interface IPedidoService
    {
        Task<IEnumerable<Pedido>> GetAllPedidosAsync();
        Task<Pedido?> GetPedidoByIdAsync(int id);
        Task<Pedido> CreatePedidoAsync(Pedido pedido);
        Task UpdatePedidoAsync(Pedido pedido);
        Task DeletePedidoAsync(int id);
        bool PedidoExists(int id);
        Task<IEnumerable<PedidoDetalle>> GetPedidoDetallesByIdPedidoAsync(int id);
        Task<PedidoDetalle> CreatePedidoDetalleAsync(PedidoDetalle pedidoDetalle);
        Task<PedidoDetalle?> GetPedidoDetalleByIdAsync(int id);
        Task DeletePedidoDetalleAsync(int id);
    }
}
