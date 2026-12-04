using ECommerce.DTOs;
using ECommerce.Responses;
namespace ECommerce.Service;
public interface ICategoryService
{
    Task<ApiResponse<bool>> CreateCategoryAsync(CreateCategoryDto createCategoryDto);
    Task<ApiResponse<CategoryDto>> GetCategoryAsync(Guid id);
    Task<ApiResponse<IEnumerable<CategoryDto>>> ListCategoriesAsync();
    Task<ApiResponse<bool>> UpdateCategoryAsync(Guid id, UpdateCategoryDto updateCategoryDto);
    Task<ApiResponse<bool>> DeleteCategoryAsync(Guid id);
    Task<ApiResponse<bool>> CategoryExistsAsync(string categoryName);
}

