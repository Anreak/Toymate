using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class UserDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<User> GetAllUsers()
        {
            return dbContext.Users;
        }

        public async Task<User?> GetUserById(int id)
        {
            return await dbContext.Users.FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}


