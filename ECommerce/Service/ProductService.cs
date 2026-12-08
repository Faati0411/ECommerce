using ECommerce.Models;
using ECommerce.Repositories;
using ECommerce.DTOs;
using ECommerce.Responses;
using Microsoft.Extensions.Logging;
namespace ECommerce.Service;

public class ProductService(IProductRepository productRepository, ILogger<ProductService> logger) : IProductService
{
    public async Task<ApiResponse<bool>> CreateProductAsync(CreateProductDto createProductDto)
    {
        try
        {
            logger.LogInformation("Creating a new product with name: {ProductName}", createProductDto.Name);
            var ProductExists = await productRepository.ProductExistsAsync(createProductDto.Name);

            logger.LogInformation("Product exists check for name {ProductName}: {Exists}", createProductDto.Name, ProductExists);
            if (ProductExists)
            {
                logger.LogWarning("Product with name {ProductName} already exists.", createProductDto.Name);
                return new ApiResponse<bool>
                {

                    Success = false,
                    Message = "Product already exists.",
                    Data = false
                };
            }

            logger.LogInformation("Creating product entity for name: {ProductName}", createProductDto.Name);
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = createProductDto.Name,
                Description = createProductDto.Description,
                CreatedAt = DateTime.UtcNow,
                CategoryId = createProductDto.CategoryId,
                CostPrice= createProductDto.CostPrice,
                SellingPrice = createProductDto.SellingPrice,
                StockQuantity = createProductDto.StockQuantity
                
            };

            logger.LogInformation("Adding product to repository: {ProductName}", createProductDto.Name);
            var result = await productRepository.AddProductAsync(product);

            logger.LogInformation("Product created successfully: {ProductName}", createProductDto.Name);
            return new ApiResponse<bool>
            {

                Success = true,
                Message = "Product created successfully.",
                Data = true
            };
        }
        catch (Exception ex)
      {
            logger.LogError(ex, "An error occurred while creating the product: {ProductName}", createProductDto.Name);
            return new ApiResponse<bool>
            {
                Success = false,
                Message = "An error occurred while creating the product.",
                Data = false
            };

        }
    }

    public async Task<ApiResponse<bool>> DeleteProductAsync(Guid id)
    {
        try
        {
            logger.LogInformation("Attempting to delete product with ID: {ProductId}", id);
            var product = await productRepository.GetProductByIdAsync(id);
            if (product == null)
            {
                logger.LogWarning("Product with ID {ProductId} not found.", id);
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Product not found.",
                    Data = false
                };
            }
            logger.LogInformation("Deleting product with ID: {ProductId}", id);
            var result = await productRepository.DeleteProductAsync(product);
            logger.LogInformation("Product with ID {ProductId} deleted successfully: {Result}", id, result);
            return new ApiResponse<bool>
            {
                Success = result,
                Message = result ? "Product deleted successfully." : "Failed to delete product.",
                Data = result
            };
        }
        catch (Exception ex)
        {

            logger.LogError(ex, "An error occurred while deleting the product with ID: {ProductId}", id);
            return new ApiResponse<bool>
            {
                Success = false,
                Message = "An error occurred while deleting the product.",
                Data = false
            };
        }
    }

    public async Task<ApiResponse<ProductDto>> GetProductAsync(Guid id)
    {
        try
        {
            var product = await productRepository.GetProductByIdAsync(id);
            if (product == null)
            {
                logger.LogWarning("Product with ID {ProductId} not found.", id);
                return new ApiResponse<ProductDto>
                {
                    Success = false,
                    Message = "Product not found.",
                    Data = null
                };
            }
            logger.LogInformation("Product with ID {ProductId} found: {ProductName}", id, product.Name);
            var productDto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description ?? string.Empty
            };
            logger.LogInformation("Product with ID {ProductId} retrieved successfully.", id);
            return new ApiResponse<ProductDto>
            {
                Success = true,
                Message = "Product retrieved successfully.",
                Data = productDto
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while retrieving the product with ID: {ProductId}", id);
            return new ApiResponse<ProductDto>
            {
                Success = false,
                Message = "An error occurred while retrieving the product.",
                Data = null
            };
        }
    }

    public async Task<ApiResponse<IEnumerable<ProductDto>>> ListProductsAsync()
    {
        try
        {
            logger.LogInformation("Retrieving all products from the repository.");
            var products = await productRepository.GetAllProductsAsync();

            logger.LogInformation("Mapping products to ProductDto.");
            var productDtos = products.Select(product => new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description ?? string.Empty
            }).ToList();
            logger.LogInformation("Products retrieved and mapped successfully. Count: {Count}", productDtos.Count());
            return new ApiResponse<IEnumerable<ProductDto>>
            {
                Success = true,
                Message = "Products retrieved successfully.",
                Data = productDtos
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while retrieving the products.");
            return new ApiResponse<IEnumerable<ProductDto>>
            {
                Success = false,
                Message = "An error occurred while retrieving the products.",
                Data = null
            };
        }
    }


    public async Task<ApiResponse<bool>> UpdateProductAsync(Guid id, UpdateProductDto updateProductDto)
    {
        try
        {
            logger.LogInformation("Attempting to update product with ID: {ProductId}", id);
            var product = await productRepository.GetProductByIdAsync( id);
            logger.LogInformation("Retrieved product for update with ID: {ProductId}", id);
            if (product == null)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Product not found.",
                    Data = false
                };
            }

            product.Name = updateProductDto.Name;
            product.Description = updateProductDto.Description;
            product.UpdatedAt = DateTime.UtcNow;

            var result = await productRepository.UpdateProductAsync(product);
            logger.LogInformation("Product with ID {ProductId} updated successfully: {Result}", id, result);
            return new ApiResponse<bool>
            {
                Success = true,
                Message = "Product updated successfully.",
                Data = result
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while updating the product with ID: {ProductId}", id);

            return new ApiResponse<bool>
            {
                Success = false,
                Message = "An error occurred while updating the product.",
                Data = false
            };
        }
    }

    public async Task<ApiResponse<bool>> ProductExistsAsync(string productName)
    {
        try
        {
            logger.LogInformation("Checking if product exists with name: {ProductName}", productName);
            var exists = await productRepository.ProductExistsAsync(productName);
            logger.LogInformation("Product exists check for name {ProductName}: {Exists}", productName, exists);
            return new ApiResponse<bool>
            {
                Success = true,
                Message = "Product existence check completed.",
                Data = exists
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while checking if the product exists with name: {ProductName}", productName);
            return new ApiResponse<bool>
            {
                Success = false,
                Message = "An error occurred while checking if the product exists.",
                Data = false
            };
        }
    }
    public async Task<ApiResponse<IEnumerable<ProductDto>>> GetProductsByCategoryIdAsync(Guid categoryId)
    {
        try
        {
            logger.LogInformation("Retrieving products for category ID: {CategoryId}", categoryId);
            var products = await productRepository.GetProductsByCategoryIdAsync(categoryId);
            logger.LogInformation("Mapping products to ProductDto for category ID: {CategoryId}", categoryId);
            var productDtos = products.Select(product => new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                CostPrice = product.CostPrice,
                SellingPrice = product.SellingPrice,
                StockQuantity = product.StockQuantity,
                CategoryId = product.CategoryId
            }).ToList();
            logger.LogInformation("Products retrieved and mapped successfully for category ID: {CategoryId}. Count: {Count}", categoryId, productDtos.Count());
            return new ApiResponse<IEnumerable<ProductDto>>
            {
                Success = true,
                Message = "Products retrieved successfully.",
                Data = productDtos
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while retrieving products for category ID: {CategoryId}", categoryId);
            return new ApiResponse<IEnumerable<ProductDto>>
            {
                Success = false,
                Message = "An error occurred while retrieving the products.",
                Data = null
            };
        }
    }
}


