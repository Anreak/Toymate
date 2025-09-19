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

        public async Task<Seller?> GetSellerById(int id)
        {
            return await dbContext.Sellers.FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}


