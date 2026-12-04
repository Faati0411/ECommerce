using ECommerce.Models;
using ECommerce.Repositories;
using static ECommerce.Service.IProductService;
namespace ECommerce.Service;
    public class ProductService : IProductService
    {
        private readonly IProductRepository productRepository;
        private readonly ICategoryRepository categoryRepository;

    public ProductService(IProductRepository productRepository,ICategoryRepository categoryRepository);
        public async Task<Product> CreateProductAsync(Product product)
        {
            // Verify the category exists using CategoryRepository
            var category = await CategoryRepository.GetProductByIdAsync(product.CategoryId);
            if (category == null)
            {
                throw new KeyNotFoundException($"Category with ID {product.CategoryId} was not found.");
            }

            // Save directly using ProductRepository
            return await ProductRepository.AddProductAsync(product);
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            var categoryExists = await categoryRepository.ExistsAsync(categoryId);
            if (!categoryExists)
            {
                throw new KeyNotFoundException($"Category with ID {categoryId} was not found.");
            }

            return await productRepository.GetByCategoryIdAsync(categoryId);
        }
    }
}

}
