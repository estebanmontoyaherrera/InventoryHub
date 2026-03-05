using System.Net.Http.Json;
using Frontend.Models;

namespace Frontend.Services
{
    public class ProductService
    {
        private readonly HttpClient _http;

        public ProductService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Product>?> GetProductsAsync()
        {
            return await _http.GetFromJsonAsync<List<Product>>("api/inventory");
        }

        public async Task<Product?> GetProductAsync(int id)
        {
            return await _http.GetFromJsonAsync<Product>($"api/inventory/{id}");
        }

        public async Task<bool> AddProductAsync(Product product)
        {
            var response = await _http.PostAsJsonAsync("api/inventory", product);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateProductAsync(Product product)
        {
            var response = await _http.PutAsJsonAsync($"api/inventory/{product.Id}", product);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/inventory/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}