using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class UseraddressDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Useraddress> GetAllAddresses()
        {
            return dbContext.Useraddresses;
        }

        public async Task<Useraddress?> GetById(int id)
        {
            return await dbContext.Useraddresses.FirstOrDefaultAsync(a => a.Id == id);
        }

        public IQueryable<Useraddress> GetByUserId(int userId)
        {
            return dbContext.Useraddresses.Where(a => a.UserId == userId);
        }

        public async Task Insert(Useraddress address)
        {
            dbContext.Add(address);
            await dbContext.SaveChangesAsync();
        }

        public async Task Update(Useraddress address)
        {
            dbContext.Attach(address);
            dbContext.Entry(address).State = EntityState.Modified;
            await dbContext.SaveChangesAsync();
        }

        public async Task Delete(Useraddress address)
        {
            dbContext.Remove(address);
            await dbContext.SaveChangesAsync();
        }
    }
}


