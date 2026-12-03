using ECommerce.Models;

namespace ECommerce.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product> AddAsync(Product product);
    Task<Product> Update(Product product);
    Task<Product> Delete(Product product);
    Task SaveChangesAsync();

}