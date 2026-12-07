using ECommerce.Data;
using ECommerce.Models;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.Repositories;
public class ProductRepository (ApplicationDbContext dbcontext) : IProductRepository
{
    public async Task<IEnumerable<Product>> GetAllProductsAsync()
    {
        return await dbcontext.products.ToListAsync();
    }

    public async Task<Product?> GetProductByIdAsync(Guid id)
    {
        return await dbcontext.products.FindAsync(id);
    }

    public async Task<bool> AddProductAsync(Product product)
    {
        await dbcontext.products.AddAsync(product);
        return await dbcontext.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateProductAsync(Product product)
    {
        dbcontext.products.Update(product);
        return await dbcontext.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteProductAsync(Product product)
    {
        dbcontext.products.Remove(product);
        return await dbcontext.SaveChangesAsync() > 0;
    }
    public async Task<bool> ProductExistsAsync(string productName)
    {
        return await dbcontext.products.AnyAsync(p => p.Name.ToLower() == productName.ToLower());
    }
    public async Task<IEnumerable<Product>> GetProductsByCategoryIdAsync(Guid categoryId)
    {
        return await dbcontext.products.Where(p => p.CategoryId == categoryId).ToListAsync();
    }
}

