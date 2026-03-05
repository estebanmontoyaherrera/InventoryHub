using Backend.Models;

namespace Backend.Services
{
    public interface IInventoryService
    {
        Task<List<Product>> GetProductsAsync();

        Task<Product> GetProductByIdAsync(int id);

        Task<Product> AddProductAsync(Product product);

        Task<Product> UpdateProductAsync(int id, Product product);

        Task<bool> DeleteProductAsync(int id);
    }
}
