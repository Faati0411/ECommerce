using ECommerce.DTOs;
using ECommerce.Models;
using ECommerce.Responses;

namespace ECommerce.Service;

    public interface IProductService
    {
    Task<ApiResponse<bool>> CreateProductAsync(CreateProductDto createProductDto);
    Task<ApiResponse<ProductDto>> GetProductAsync(Guid id);
    Task<ApiResponse<IEnumerable<ProductDto>>> ListProductsAsync();
    Task<ApiResponse<bool>> UpdateProductAsync(Guid id, UpdateProductDto updateProductDto);
    Task<ApiResponse<bool>> DeleteProductAsync(Guid id);
    Task<ApiResponse<bool>> ProductExistsAsync(string productName);
    Task<ApiResponse<IEnumerable<ProductDto>>> GetProductsByCategoryIdAsync(Guid categoryId);

}




