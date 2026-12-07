using ECommerce.DTOs;
using ECommerce.Responses;
namespace ECommerce.Service;
public interface ICategoryService
{
    Task<ApiResponse<bool>> CreateCategoryAsync(CreateCategoryDto createCategoryDto);
    Task<ApiResponse<CategoryDto>> GetCategoryAsync(int id);
    Task<ApiResponse<IEnumerable<CategoryDto>>> ListCategoriesAsync();
    Task<ApiResponse<bool>> UpdateCategoryAsync(int id, UpdateCategoryDto updateCategoryDto);
    Task<ApiResponse<bool>> DeleteCategoryAsync(int id);
    Task<ApiResponse<bool>> CategoryExistsAsync(string categoryName);
}

