using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class DistrictDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<District> GetAll()
        {
            return dbContext.Districts;
        }

        public async Task<List<District>> GetDistrictsByProvinceIdAsync(uint provinceId)
        {
            return await dbContext.Districts
                .Where(d => d.ProvinceId == provinceId)
                .ToListAsync();
        }

        public async Task<District?> GetById(uint id)
        {
            return await dbContext.Districts.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<int> Update(District entity)
        {
            dbContext.Attach(entity);
            dbContext.Entry(entity).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(District entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(District entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
