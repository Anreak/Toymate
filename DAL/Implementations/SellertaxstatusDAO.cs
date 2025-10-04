using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class SellertaxstatusDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Sellertaxstatus> GetAll()
        {
            return dbContext.Sellertaxstatuses;
        }

        public async Task<Sellertaxstatus?> GetById(uint id)
        {
            return await dbContext.Sellertaxstatuses.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<int> Update(Sellertaxstatus entity)
        {
            dbContext.Attach(entity);
            dbContext.Entry(entity).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Sellertaxstatus entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Sellertaxstatus entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
