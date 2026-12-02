using ECommerce.Data;
using ECommerce.Models;
using ECommerce.Repositories;
using Microsoft.EntityFrameworkCore;

namespace YourProjectName.Repositories.Implementations;

public class CategoryRepository : ICategoryRepository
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

    public async Task AddAsync(Category category)
    {
        await _dbcontext.Categories.AddAsync(category);
    }

    public void Update(Category category)
    {
        _dbcontext.Categories.Update(category);
    }

    public void Delete(Category category)
    {
        _dbcontext.Categories.Remove(category);
    }

    public async Task SaveChangesAsync()
    {
        await _dbcontext.SaveChangesAsync();
    }
}
