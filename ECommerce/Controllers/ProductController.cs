using ECommerce.DTOs;
using ECommerce.Service;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController(IProductService productService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> ListProducts()
        {
            var response = await productService.ListProductsAsync();
            return Ok(response);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetProduct(Guid id)
        {
            var response = await productService.GetProductAsync(id);

            if (response == null)
                return NotFound("Product not found.");

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(
            [FromBody] CreateProductDto productDto)
        {
            var product = await productService.CreateProductAsync(productDto);
            return Ok(product);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateProduct(
            Guid id,
            [FromBody] UpdateProductDto productDto)
        {
            var response = await productService.UpdateProductAsync(id, productDto);

            if (response == null)
                return NotFound("Product not found.");

            return Ok(response);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            var response = await productService.DeleteProductAsync(id);

            if (!response.Success)
                return BadRequest("Failed to delete product.");

            return NoContent();
        }

        [HttpGet("category/{categoryId:guid}")]
        public async Task<IActionResult> GetProductsByCategoryId(Guid categoryId)
        {
            var response = await productService.GetProductsByCategoryIdAsync(categoryId);
            return Ok(response);
        }
    }

