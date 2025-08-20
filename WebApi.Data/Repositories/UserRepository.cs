using Microsoft.EntityFrameworkCore;
using WebApi.Data.Data;
using WebApi.Data.Models;

namespace WebApi.Data.Repositories;

public class UserRepository(AppDbContext context) : GenericRepository<User>(context)
{
    public async Task<User> GetByUserNameAsync(string username)
    {
        return await context.Users.FirstOrDefaultAsync(u => u.UserName == username);
    }

   

}
