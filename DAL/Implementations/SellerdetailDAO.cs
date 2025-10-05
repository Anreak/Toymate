using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class SellerdetailDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Sellerdetail> GetAll()
        {
            return dbContext.Sellerdetails;
        }

        public async Task<Sellerdetail?> GetById(uint id)
        {
            return await dbContext.Sellerdetails.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Sellerdetail?> GetBySellerId(uint id)
        {
            return await dbContext.Sellerdetails.FirstOrDefaultAsync(e => e.SellerId == id);
        }

        public async Task<int> Update(Sellerdetail entity)
        {
            dbContext.Attach(entity);
            dbContext.Entry(entity).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Sellerdetail entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Sellerdetail entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
