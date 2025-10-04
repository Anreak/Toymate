using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class InternalbankdepositDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Internalbankdeposit> GetAll()
        {
            return dbContext.Internalbankdeposits;
        }

        public async Task<Internalbankdeposit?> GetById(uint id)
        {
            return await dbContext.Internalbankdeposits.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<int> Update(Internalbankdeposit entity)
        {
            dbContext.Attach(entity);
            dbContext.Entry(entity).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Internalbankdeposit entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Internalbankdeposit entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
