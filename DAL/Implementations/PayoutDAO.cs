using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class PayoutDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Payout> GetAll()
        {
            return dbContext.Payouts;
        }

        public async Task<Payout?> GetById(uint id)
        {
            return await dbContext.Payouts.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<int> Update(Payout entity)
        {
            dbContext.Attach(entity);
            dbContext.Entry(entity).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Payout entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Payout entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
