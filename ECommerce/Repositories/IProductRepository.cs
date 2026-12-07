using ECommerce.Models;

namespace ECommerce.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllProductsAsync();
    Task<Product?> GetProductByIdAsync(int id);
    Task<bool> AddProductAsync(Product product);
    Task<bool> UpdateProductAsync(Product product);
    Task<bool> DeleteProductAsync(Product product);
    Task<bool> ProductExistsAsync(string productName);
    Task<IEnumerable<Product>> GetProductsByCategoryIdAsync(int categoryId);

}
