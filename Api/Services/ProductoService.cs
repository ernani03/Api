using Api.Models;
using Api.Repositories;

namespace Api.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _repository;

        public ProductoService(IProductoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Producto>> GetAllProductosAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Producto?> GetProductoByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Producto> CreateProductoAsync(Producto producto)
        {
            await _repository.AddAsync(producto);
            return producto;
        }

        public async Task UpdateProductoAsync(Producto producto)
        {
            await _repository.UpdateAsync(producto);
        }

        public async Task DeleteProductoAsync(int id)
        {
            var producto = await _repository.GetByIdAsync(id);
            if (producto != null)
            {
                await _repository.DeleteAsync(producto);
            }
        }

        public bool ProductoExists(int id)
        {
            return _repository.Exists(id);
        }
    }
}
