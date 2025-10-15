using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class SupportticketDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Supportticket> GetAll()
        {
            return dbContext.Supporttickets;
        }

        public async Task<Supportticket?> GetById(uint id)
        {
            return await dbContext.Supporttickets.Include(s=>s.User).FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<int> Update(Supportticket entity)
        {
            dbContext.Attach(entity);
            dbContext.Entry(entity).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Supportticket entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Supportticket entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
