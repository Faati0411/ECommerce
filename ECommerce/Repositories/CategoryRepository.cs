using ECommerce.Data;
using ECommerce.Models;
using ECommerce.Repositories;
using Microsoft.EntityFrameworkCore;

namespace YourProjectName.Repositories.Implementations;

public class CategoryRepository 
{
    private readonly ApplicationDbContext _dbcontext;

    public CategoryRepository(ApplicationDbContext dbcontext)
    {
        _dbcontext = dbcontext;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _dbcontext.Categories.ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _dbcontext.Categories.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Category> AddAsync(Category category)
    {
        await _dbcontext.Categories.AddAsync(category);
        return category;
    }

    public Task<Category> Update(Category category)
    {
        _dbcontext.Categories.Update(category);
        return Task.FromResult(category);
    }

    public Task<Category> Delete(Category category)
    {
        _dbcontext.Categories.Remove(category);
        return Task.FromResult(category);
    }

    public async Task SaveChangesAsync()
    {
        await _dbcontext.SaveChangesAsync();
    }
}
