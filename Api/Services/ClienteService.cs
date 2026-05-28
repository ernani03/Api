using Api.Models;
using Api.Repositories;

namespace Api.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _repository;

        public ClienteService(IClienteRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Cliente>> GetAllClientesAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Cliente?> GetClienteByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Cliente> CreateClienteAsync(Cliente cliente)
        {
            await _repository.AddAsync(cliente);
            return cliente;
        }

        public async Task UpdateClienteAsync(Cliente cliente)
        {
            await _repository.UpdateAsync(cliente);
        }

        public async Task DeleteClienteAsync(int id)
        {
            var cliente = await _repository.GetByIdAsync(id);
            if (cliente != null)
            {
                await _repository.DeleteAsync(cliente);
            }
        }

        public bool ClienteExists(int id)
        {
            return _repository.Exists(id);
        }
    }
}
