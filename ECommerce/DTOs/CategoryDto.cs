using ECommerce.Models;

namespace ECommerce.DTOs;

public class CategoryDto
{
    public Guid Id { get; set; }
    public required string CategoryName { get; set; } 
    public required string Description { get; set; } 
}
