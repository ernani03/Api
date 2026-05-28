using Api.Models;
using Api.Repositories;

namespace Api.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _repository;

        public PedidoService(IPedidoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Pedido>> GetAllPedidosAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Pedido?> GetPedidoByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Pedido> CreatePedidoAsync(Pedido pedido)
        {
            await _repository.AddAsync(pedido);
            return pedido;
        }

        public async Task UpdatePedidoAsync(Pedido pedido)
        {
            await _repository.UpdateAsync(pedido);
        }

        public async Task DeletePedidoAsync(int id)
        {
            var pedido = await _repository.GetByIdAsync(id);
            if (pedido != null)
            {
                await _repository.DeleteAsync(pedido);
            }
        }

        public bool PedidoExists(int id)
        {
            return _repository.Exists(id);
        }
    }
}
