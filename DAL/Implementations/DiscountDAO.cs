using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class DiscountDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Discount> GetAllDiscounts()
        {
            return dbContext.Discounts;
        }

        public async Task<Discount?> GetDiscountById(uint discountId)
        {
            return await dbContext.Discounts.FirstOrDefaultAsync(d => d.Id == discountId);
        }

        public async Task<Discount?> GetDiscountByCode(string code)
        {
            return await dbContext.Discounts.FirstOrDefaultAsync(d => d.Code == code);
        }

        public async Task<int> InsertDiscount(Discount discount)
        {
            dbContext.Add(discount);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> UpdateDiscount(Discount discount)
        {
            dbContext.Attach(discount);
            dbContext.Entry(discount).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> DeleteDiscount(Discount discount)
        {
            dbContext.Remove(discount);
            return await dbContext.SaveChangesAsync();
        }
    }
}


