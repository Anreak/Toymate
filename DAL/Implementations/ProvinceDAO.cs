using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class ProvinceDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Province> GetAll()
        {
            return dbContext.Provinces;
        }

        public async Task<Province?> GetById(uint id)
        {
            return await dbContext.Provinces.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<int> Update(Province entity)
        {
            dbContext.Attach(entity);
            dbContext.Entry(entity).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Province entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Province entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
