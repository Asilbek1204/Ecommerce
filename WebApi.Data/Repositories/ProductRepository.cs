using Microsoft.EntityFrameworkCore;
using WebApi.Data.Data;
using WebApi.Data.Models;
using WebApi.Shared.DTO;

namespace WebApi.Data.Repositories;

public class ProductRepository
{
    public readonly AppDbContext context;

    public ProductRepository(AppDbContext context)


    {
       this.context = context;
    }

    public async Task<List<Product>> FilterProductsAsync(ProductFilterDto filterDto)
    {
        var products = context.Products
            .Include(p => p.Category)
            .Include(p => p.Reviews)
            .AsQueryable();

        if (!string.IsNullOrEmpty(filterDto.Query))
        {
            products = products.Where(p =>
                p.Name.Contains(filterDto.Query) ||
                p.Description.Contains(filterDto.Query));
        }

        if (filterDto.MinPrice != null)
        {
            products = products.Where(p => p.Price >= filterDto.MinPrice);
        }

        if (filterDto.MaxPrice != null)
        {
            products = products.Where(p => p.Price <= filterDto.MaxPrice);
        }

        if (filterDto.Size.HasValue)
        {
            products = products.Where(p => p.Size == filterDto.Size);
        }

        if (filterDto.Color.HasValue)
        {
            products = products.Where(p => p.Color == filterDto.Color);
        }

        if (filterDto.CategoryId != null)
        {
            products = products.Where(p => p.CategoryId == filterDto.CategoryId);
        }

        products = products.OrderBy(p=> p.Id);

        if (filterDto.Offset > 0)
        {
            products = products.Skip(filterDto.Offset.Value);
        }

        if (filterDto.Limit > 0)
        {
            products = products.Take(filterDto.Limit.Value);
        }

        return await products.ToListAsync();
    }
    
    public async Task<Product?> GetByIdAsync(int id)
    {
        return await context.Products
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Product?> GetProductReviewByIdAsync(int id)
    {
        return await context.Products
            .Include(p => p.Reviews)
            .FirstOrDefaultAsync(p => p.Id == id);
    }



    public async Task CreateAsync(Product product)
    {
        context.Products.Add(product);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        context.Products.Update(product);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Product product)
    {
        context.Products.Remove(product);
        await context.SaveChangesAsync();
    }
}

