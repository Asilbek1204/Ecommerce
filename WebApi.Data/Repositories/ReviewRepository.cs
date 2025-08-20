
using Microsoft.EntityFrameworkCore;
using WebApi.Data.Data;
using WebApi.Data.Models;

namespace WebApi.Data.Repositories;

public class ReviewRepository(AppDbContext context) : GenericRepository<Review>(context)
{
   public async Task<List<Review>> GetProductReviewsAsync(int productId)
   {
        var reviews = await context.Reviews.Where(r => r.ProductId == productId).ToListAsync();
        return reviews;
   }
    public async Task<Product> GetProductReviewByIdAsync(int productId)
    {
          var product = await context.Products.FirstOrDefaultAsync(p => p.Id == productId);
          return product;
    }

}
