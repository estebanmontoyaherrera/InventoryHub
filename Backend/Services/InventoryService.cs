using Backend.Data;
using Backend.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;
namespace Backend.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly InventoryDbContext _context;
        private readonly IMemoryCache _cache;

        public InventoryService(InventoryDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<List<Product>> GetProductsAsync()
        {
            if (!_cache.TryGetValue("products", out List<Product> products))
            {
                products = await _context.Products.ToListAsync();

                _cache.Set("products", products,
                    TimeSpan.FromMinutes(5));
            }

            return products;
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Product> AddProductAsync(Product product)
        {
            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            _cache.Remove("products");

            return product;
        }

        public async Task<Product> UpdateProductAsync(int id, Product product)
        {
            var existing = await _context.Products.FindAsync(id);

            if (existing == null)
                return null;

            existing.Name = product.Name;
            existing.Category = product.Category;
            existing.Quantity = product.Quantity;
            existing.Price = product.Price;

            await _context.SaveChangesAsync();

            _cache.Remove("products");

            return existing;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return false;

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            _cache.Remove("products");

            return true;
        }
    }
}
