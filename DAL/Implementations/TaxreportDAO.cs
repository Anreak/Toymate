using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class TaxreportDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Taxreport> GetAll()
        {
            return dbContext.Taxreports;
        }

        public async Task<Taxreport?> GetById(uint id)
        {
            return await dbContext.Taxreports.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<int> Update(Taxreport entity)
        {
            dbContext.Attach(entity);
            dbContext.Entry(entity).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Taxreport entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Taxreport entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
