using ECommerce.Data;
using ECommerce.Models;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.Repositories;
public class ProductRepository 
{
    private readonly ApplicationDbContext _dbcontext;

    public ProductRepository(ApplicationDbContext dbcontext)
    {
        _dbcontext = dbcontext;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _dbcontext.products.ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _dbcontext.products.FindAsync(id);
    }

    public async Task<Product> AddAsync(Product product)
    {
        await _dbcontext.products.AddAsync(product);
        return product;
    }

    public Task<Product> Update(Product product)
    {
        _dbcontext.products.Update(product);
        return Task.FromResult(product);
    }

    public Task<Product> Delete(Product product)
    {
        _dbcontext.products.Remove(product);
        return Task.FromResult(product) ;
    }

    public async Task SaveChangesAsync()
    {
        await _dbcontext.SaveChangesAsync();
    }
}

