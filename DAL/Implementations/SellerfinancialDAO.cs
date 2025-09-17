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

        public async Task<Sellerfinancial?> GetById(int id)
        {
            return await dbContext.Sellerfinancials.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Sellerfinancial?> GetBySellerId(int sellerId)
        {
            return await dbContext.Sellerfinancials.FirstOrDefaultAsync(s => s.SellerId == sellerId);
        }

        public async Task Insert(Sellerfinancial sf)
        {
            dbContext.Add(sf);
            await dbContext.SaveChangesAsync();
        }

        public async Task Update(Sellerfinancial sf)
        {
            dbContext.Attach(sf);
            dbContext.Entry(sf).State = EntityState.Modified;
            await dbContext.SaveChangesAsync();
        }

        public async Task Delete(Sellerfinancial sf)
        {
            dbContext.Remove(sf);
            await dbContext.SaveChangesAsync();
        }
    }
}


