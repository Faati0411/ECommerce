using ECommerce.Models;

namespace ECommerce.Service;

    public interface IProductService
    { 
        public interface IProductService
        {
        Task<Product> CreateProductAsync(Product product);

        Task<IEnumerable<Product>> GetProductsByCategoryAsync(Guid categoryId);
        Task<Product> GetProductByIdAsync(Guid productId);
        Task<bool>AddProductAsync(Product product);
        Task<bool> UpdateProductAsync(Product product);
        Task<bool> DeleteProductAsync(Guid productId);
        }
    }




