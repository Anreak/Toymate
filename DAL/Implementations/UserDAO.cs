using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class UserDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<User> GetAllUsers(bool getRole = false)
        {
            if (getRole)
            {
                return dbContext.Users.Include("Roles");
            }
            return dbContext.Users;
        }

        public async Task<User?> GetUserById(Guid id, bool getSeller = false)
        {
            if (getSeller)
            {
                return await dbContext.Users.Include("Seller")
                                            .FirstOrDefaultAsync(u => u.Id == id);
            }
            return await dbContext.Users.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User?> GetUserByEmail(string email, bool getSeller = false, bool getRole = false)
        {
            string encryptedEmail = EncryptionHelper.Encrypt(email);
            if (getRole && getSeller)
            {
                return await dbContext.Users.Include("Roles")
                                            .Include("Seller")
                                            .FirstOrDefaultAsync(u => u.EmailEncrypted == encryptedEmail);
            }
            if (getSeller)
            {
                return await dbContext.Users.Include("Seller")
                                            .FirstOrDefaultAsync(u => u.EmailEncrypted == encryptedEmail);
            }
            return await dbContext.Users.FirstOrDefaultAsync(u => u.EmailEncrypted == encryptedEmail);
        }

        public async Task AddUser(User user)
        {
            await dbContext.Users.AddAsync(user);
            await dbContext.SaveChangesAsync();
        }

        public async Task UpdateUser(User user)
        {
            dbContext.Users.Update(user);
            await dbContext.SaveChangesAsync();
        }

        public async Task DeleteUser(User user)
        {
            dbContext.Users.Remove(user);
            await dbContext.SaveChangesAsync();
        }
    }
}


