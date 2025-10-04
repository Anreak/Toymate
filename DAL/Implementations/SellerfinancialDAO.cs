using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class SellerfinancialDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Sellerfinancial> GetAllSellerFinancials()
        {
            return dbContext.Sellerfinancials;
        }

        public async Task<Sellerfinancial?> GetById(uint id)
        {
            return await dbContext.Sellerfinancials.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Sellerfinancial?> GetBySellerId(uint sellerId)
        {
            return await dbContext.Sellerfinancials.FirstOrDefaultAsync(s => s.SellerId == sellerId);
        }

        public async Task<int> Insert(Sellerfinancial sf)
        {
            dbContext.Add(sf);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Update(Sellerfinancial sf)
        {
            dbContext.Attach(sf);
            dbContext.Entry(sf).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Sellerfinancial sf)
        {
            dbContext.Remove(sf);
            return await dbContext.SaveChangesAsync();
        }
    }
}


