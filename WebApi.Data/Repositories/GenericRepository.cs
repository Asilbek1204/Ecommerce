using Microsoft.EntityFrameworkCore;
using WebApi.Data.Data;
using WebApi.Data.Models;

namespace WebApi.Data.Repositories;

public class GenericRepository<T>(AppDbContext context) where T : class, IEntity
{
    public async Task<List<T>> GetAllAsync()
    {
        return await context.Set<T>().ToListAsync();
    }
    public async Task<T> GetByIdAsync(int id)
    {
        return await context.Set<T>().FirstOrDefaultAsync(c => c.Id == id);
    }
    public async Task CreateAsync(T entity)
    {
        await context.Set<T>().AddAsync( entity);
        await context.SaveChangesAsync();
    }
    public async Task UpdateAsync(T entity)
    {
        context.Set<T>().Update( entity);
        await context.SaveChangesAsync();
    }
    public async Task DeleteAsync(T entity)
    {
        context.Set<T>().Remove( entity);
        await context.SaveChangesAsync();
    }

}
