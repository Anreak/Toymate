using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class BlacklistedentryDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Blacklistedentry> GetAll()
        {
            return dbContext.Blacklistedentries;
        }

        public async Task<Blacklistedentry?> GetById(int id)
        {
            return await dbContext.Blacklistedentries.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<int> Update(Blacklistedentry entity)
        {
            dbContext.Attach(entity);
            dbContext.Entry(entity).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Blacklistedentry entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Blacklistedentry entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
