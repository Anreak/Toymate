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

        public async Task<Useraddress?> GetById(uint id)
        {
            return await dbContext.Useraddresses.Include("Province").Include("District").Include("Ward").FirstOrDefaultAsync(a => a.Id == id);
        }

        public IQueryable<Useraddress> GetByUserId(Guid userId)
        {
            return dbContext.Useraddresses.Include("Province").Include("District").Include("Ward").Where(a => a.UserId == userId);
        }

        public async Task<int> Insert(Useraddress address)
        {
            dbContext.Add(address);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Update(Useraddress address)
        {
            dbContext.Attach(address);
            dbContext.Entry(address).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Useraddress address)
        {
            dbContext.Remove(address);
            return await dbContext.SaveChangesAsync();
        }
    }
}


