using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class WardDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Ward> GetAll()
        {
            return dbContext.Wards;
        }
        public async Task<List<Ward>> GetWardsByDistrictIdAsync(uint districtId)
        {
            return await dbContext.Wards
                .Where(w => w.DistrictId == districtId)
                .ToListAsync();
        }

        public async Task<Ward?> GetById(uint id)
        {
            return await dbContext.Wards.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<int> Update(Ward entity)
        {
            dbContext.Attach(entity);
            dbContext.Entry(entity).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Ward entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Ward entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
