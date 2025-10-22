using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class SellerDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Seller> GetAllSellers(bool sellerDetails=false)
        {
            if(sellerDetails)
            {
                return dbContext.Sellers.Include(s => s.Sellerdetail);
            }
            return dbContext.Sellers;
        }

        public async Task<Seller?> GetById(
            uint id,
            bool getDetail = false,
            bool getFinancial = false,
            bool getAddress = false,
            bool getUser = false)
        {
            var query = dbContext.Sellers.AsQueryable();

            if (getDetail)
            {
                if (getAddress == true)
                    query = query.Include(s => s.Sellerdetail).ThenInclude(sd => sd.BusinessAddress);
                else
                    query = query.Include(s => s.Sellerdetail);
            }
            if(getUser)
                query = query.Include(a=>a.User);
            if (getFinancial)
                query = query.Include("Sellerfinancial");

            return await query.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Seller?> GetByUserId(Guid userId, bool getDetail = false, bool getFinancial = false)
        {
            var query = dbContext.Sellers.AsQueryable();

            if (getDetail)
                query = query.Include(s => s.Sellerdetail);
            if (getFinancial)
                query = query.Include(s => s.Sellerfinancial);

            return await query.FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task<int> Insert(Seller seller)
        {
            dbContext.Add(seller);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Update(Seller seller)
        {
            dbContext.Update(seller);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Seller seller)
        {
            dbContext.Remove(seller);
            return await dbContext.SaveChangesAsync();
        }
    }
}


