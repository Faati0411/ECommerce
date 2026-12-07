using ECommerce.Data;
using ECommerce.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repositories;

public class CategoryRepository(ApplicationDbContext dbcontext) : ICategoryRepository
{
    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        return await dbcontext.Categories.ToListAsync();
    }

    public async Task<Category?> GetCategoryByIdAsync(Guid id)
    {
        return await dbcontext.Categories.FindAsync(id);
    }

    public async Task<bool> CategoryExistsAsync(string categoryName, Guid? excludeId = null)
    {
        return await dbcontext.Categories.AnyAsync(c => c.Name.ToLower() == categoryName.ToLower() && (!excludeId.HasValue || c.Id != excludeId.Value));
    }
    public async Task<bool> AddAsync(Category category)
    {
        await dbcontext.Categories.AddAsync(category);
        return await dbcontext.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(Category category)
    {
        dbcontext.Categories.Update(category);
        return await dbcontext.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(Category category)
    {
        dbcontext.Categories.Remove(category);
        return await dbcontext.SaveChangesAsync() > 0;
    }    
}
