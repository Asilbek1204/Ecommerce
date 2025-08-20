using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WebApi.Data.Data;
using WebApi.Data.Models;

namespace WebApi.Data.Repositories;

public  class CategoryRepository(AppDbContext context) : GenericRepository<Category>(context)
{
   
}
