using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class RefundDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Refund> GetAll()
        {
            return dbContext.Refunds;
        }

        public async Task<Refund?> GetById(uint id)
        {
            return await dbContext.Refunds.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Refund?> GetByOrderId(uint id)
        {
            return await dbContext.Refunds.FirstOrDefaultAsync(e => e.OrderId == id);
        }

        public async Task<int> Update(Refund entity)
        {
            dbContext.Update(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Refund entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Refund entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
