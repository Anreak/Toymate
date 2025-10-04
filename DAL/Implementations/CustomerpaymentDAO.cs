using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class CustomerpaymentDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Customerpayment> GetAll()
        {
            return dbContext.Customerpayments;
        }

        public async Task<Customerpayment?> GetById(uint id)
        {
            return await dbContext.Customerpayments.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<int> Update(Customerpayment entity)
        {
            dbContext.Attach(entity);
            dbContext.Entry(entity).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Customerpayment entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Customerpayment entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
