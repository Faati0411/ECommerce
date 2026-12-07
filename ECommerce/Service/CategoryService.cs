using ECommerce.Models;
using ECommerce.Repositories;
using ECommerce.DTOs;
using ECommerce.Responses;
using Microsoft.Extensions.Logging;
namespace ECommerce.Service;

public class CategoryService(ICategoryRepository categoryRepository, ILogger<CategoryService> logger) : ICategoryService
{
    public async Task<ApiResponse<bool>> CreateCategoryAsync(CreateCategoryDto createCategoryDto)
    {
        try
        {
            logger.LogInformation("Creating a new category with name: {CategoryName}", createCategoryDto.CategoryName);
            var categories = await categoryRepository.GetAllCategoriesAsync();
            var CategoryExists = categories.Any(c => string.Equals(
                c.Name,
                createCategoryDto.CategoryName,
               StringComparison.OrdinalIgnoreCase));

            logger.LogInformation("Category exists check for name {CategoryName}: {Exists}", createCategoryDto.CategoryName, CategoryExists);
            if (CategoryExists)
            {
                logger.LogWarning("Category with name {CategoryName} already exists.", createCategoryDto.CategoryName);
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Category already exists.",
                    Data = false
                };
            }

            logger.LogInformation("Creating category entity for name: {CategoryName}", createCategoryDto.CategoryName);
            var category = new Category
            {
                Id = 0, // This will be set by the database
                Name = createCategoryDto.CategoryName,
                Description = createCategoryDto.Description,
                CreatedAt = DateTime.UtcNow
            };

            logger.LogInformation("Adding category to repository: {CategoryName}", createCategoryDto.CategoryName);
            var result = await categoryRepository.AddAsync(category);

            logger.LogInformation("Category created successfully: {CategoryName}", createCategoryDto.CategoryName);
            return new ApiResponse<bool>
            {

                Success = true,
                Message = "Category created successfully.",
                Data = true
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while creating the category: {CategoryName}", createCategoryDto.CategoryName);
            return new ApiResponse<bool>
            {
                Success = false,
                Message = "An error occurred while creating the category.",
                Data = false
            };

        }
    }

    public async Task<ApiResponse<bool>> DeleteCategoryAsync(int id)
    {
        try
        {
            logger.LogInformation("Attempting to delete category with ID: {CategoryId}", id);
            var category = await categoryRepository.GetCategoryByIdAsync(id);
            if (category == null)
            {
                logger.LogWarning("Category with ID {CategoryId} not found.", id);
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Category not found.",
                    Data = false
                };
            }
            logger.LogInformation("Deleting category with ID: {CategoryId}", id);
            var result = await categoryRepository.DeleteAsync(category);
            logger.LogInformation("Category with ID {CategoryId} deleted successfully: {Result}", id, result);
            return new ApiResponse<bool>
            {
                Success = result,
                Message = result ? "Category deleted successfully." : "Failed to delete category.",
                Data = result
            };
        }
        catch (Exception ex)
        {

            logger.LogError(ex, "An error occurred while deleting the category with ID: {CategoryId}", id);
            return new ApiResponse<bool>
            {
                Success = false,
                Message = "An error occurred while deleting the category.",
                Data = false
            };
        }
    }

    public async Task<ApiResponse<CategoryDto>> GetCategoryAsync(int id)
    {
        try
        {
            var category = await categoryRepository.GetCategoryByIdAsync(id);
            if (category == null)
            {
                logger.LogWarning("Category with ID {CategoryId} not found.", id);
                return new ApiResponse<CategoryDto>
                {
                    Success = false,
                    Message = "Category not found.",
                    Data = null
                };
            }
            logger.LogInformation("Category with ID {CategoryId} found: {CategoryName}", id, category.Name);
            var categoryDto = new CategoryDto
            {
                Id = category.Id,
                CategoryName = category.Name,
                Description = category.Description ?? string.Empty
            };
            logger.LogInformation("Category with ID {CategoryId} retrieved successfully.", id);
            return new ApiResponse<CategoryDto>
            {
                Success = true,
                Message = "Category retrieved successfully.",
                Data = categoryDto
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while retrieving the category with ID: {CategoryId}", id);
            return new ApiResponse<CategoryDto>
            {
                Success = false,
                Message = "An error occurred while retrieving the category.",
                Data = null
            };
        }
    }

    public async Task<ApiResponse<IEnumerable<CategoryDto>>> ListCategoriesAsync()
    {
        try
        {
            logger.LogInformation("Retrieving all categories from the repository.");
            var categories = await categoryRepository.GetAllCategoriesAsync();

            logger.LogInformation("Mapping categories to CategoryDto.");
            var categoryDtos = categories.Select(category => new CategoryDto
            {
                Id = category.Id,
                CategoryName = category.Name,
                Description = category.Description ?? string.Empty
            }).ToList();
            logger.LogInformation("Categories retrieved and mapped successfully. Count: {Count}", categoryDtos.Count());
            return new ApiResponse<IEnumerable<CategoryDto>>
            {
                Success = true,
                Message = "Categories retrieved successfully.",
                Data = categoryDtos
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while retrieving the categories.");
            return new ApiResponse<IEnumerable<CategoryDto>>
            {
                Success = false,
                Message = "An error occurred while retrieving the categories.",
                Data = null
            };
        }
    }


    public async Task<ApiResponse<bool>> UpdateCategoryAsync(int id, UpdateCategoryDto updateCategoryDto)
    {
        try
        {
            logger.LogInformation("Attempting to update category with ID: {CategoryId}", id);
            var category = await categoryRepository.GetCategoryByIdAsync(id);
            logger.LogInformation("Retrieved category for update with ID: {CategoryId}", id);
            if (category == null)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Category not found.",
                    Data = false
                };
            }

            category.Name = updateCategoryDto.CategoryName;
            category.Description = updateCategoryDto.Description;
            category.UpdatedAt = DateTime.UtcNow;

            var result = await categoryRepository.UpdateAsync(category);
            logger.LogInformation("Category with ID {CategoryId} updated successfully: {Result}", id, result);
            return new ApiResponse<bool>
            {
                Success = true,
                Message = "Category updated successfully.",
                Data = result
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while updating the category with ID: {CategoryId}", id);

            return new ApiResponse<bool>
            {
                Success = false,
                Message = "An error occurred while updating the category.",
                Data = false
            };
        }
    }

    public async Task<ApiResponse<bool>> CategoryExistsAsync(string categoryName)
    {
        try
        {
            logger.LogInformation("Checking if category exists with name: {CategoryName}", categoryName);
            var exists = await categoryRepository.CategoryExistsAsync(categoryName);
            logger.LogInformation("Category exists check for name {CategoryName}: {Exists}", categoryName, exists);
            return new ApiResponse<bool>
            {
                Success = true,
                Message = "Category existence check completed.",
                Data = exists
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while checking if the category exists with name: {CategoryName}", categoryName);
            return new ApiResponse<bool>
            {
                Success = false,
                Message = "An error occurred while checking if the category exists.",
                Data = false
            };
        }
    }
}


