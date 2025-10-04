using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class TransactionDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Transaction> GetAll()
        {
            return dbContext.Transactions;
        }

        public async Task<Transaction?> GetById(uint id)
        {
            return await dbContext.Transactions.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<int> Update(Transaction entity)
        {
            dbContext.Attach(entity);
            dbContext.Entry(entity).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Transaction entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Transaction entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
