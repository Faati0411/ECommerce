using Microsoft.AspNetCore.Mvc;
using ECommerce.DTOs;
using ECommerce.Responses;
using ECommerce.Service;

namespace ECommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController(ICategoryService categoryService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> ListCategories()
        {
            var response = await categoryService.ListCategoriesAsync();

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetCategory(Guid id)
        {
            var response = await categoryService.GetCategoryAsync(id);

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(
            [FromBody] CreateCategoryDto createCategoryDto)
        {
            var response = await categoryService.CreateCategoryAsync(createCategoryDto);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateCategory(
            Guid id,
            [FromBody] UpdateCategoryDto updateCategoryDto)
        {
            var response = await categoryService.UpdateCategoryAsync(id, updateCategoryDto);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteCategory(Guid id)
        {
            var response = await categoryService.DeleteCategoryAsync(id);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        [HttpGet("exists/{categoryName}")]
        public async Task<IActionResult> CategoryExists(string categoryName)
        {
            var response = await categoryService.CategoryExistsAsync(categoryName);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }
    }
}