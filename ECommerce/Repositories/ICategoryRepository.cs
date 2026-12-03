using ECommerce.Models;

namespace ECommerce.Repositories;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<Category> AddAsync(Category category);
    Task<Category> Update(Category category);
    Task<Category> Delete(Category category);
    Task SaveChangesAsync();
}

