using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class SellerDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Seller> GetAllSellers()
        {
            return dbContext.Sellers;
        }

        public async Task<Seller?> GetById(uint id)
        {
            return await dbContext.Sellers.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Seller?> GetByUserId(Guid userId, bool getDetail = false, bool getFinancial = false)
        {
            if (getDetail && getFinancial)
            {
                return await dbContext.Sellers
                                      .Include("Sellerdetail")
                                      .Include("Sellerfinancial")
                                      .FirstOrDefaultAsync(s => s.UserId == userId);
            }
            if (getDetail)
            {
                return await dbContext.Sellers
                                      .Include("Sellerdetail")
                                      .FirstOrDefaultAsync(s => s.UserId == userId);
            }
            if (getFinancial)
            {
                return await dbContext.Sellers
                                      .Include("Sellerfinancial")
                                      .FirstOrDefaultAsync(s => s.UserId == userId);
            }
            return await dbContext.Sellers.FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task<int> Insert(Seller seller)
        {
            dbContext.Add(seller);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Update(Seller seller)
        {
            dbContext.Attach(seller);
            dbContext.Entry(seller).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Seller seller)
        {
            dbContext.Remove(seller);
            return await dbContext.SaveChangesAsync();
        }
    }
}


