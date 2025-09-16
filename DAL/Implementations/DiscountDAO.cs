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

        public async Task<Discount?> GetDiscountById(int discountId)
        {
            return await dbContext.Discounts.FirstOrDefaultAsync(d => d.Id == discountId);
        }

        public async Task<Discount?> GetDiscountByCode(string code)
        {
            return await dbContext.Discounts.FirstOrDefaultAsync(d => d.Code == code);
        }

        public async Task InsertDiscount(Discount discount)
        {
            dbContext.Add(discount);
            await dbContext.SaveChangesAsync();
        }

        public async Task UpdateDiscount(Discount discount)
        {
            dbContext.Attach(discount);
            dbContext.Entry(discount).State = EntityState.Modified;
            await dbContext.SaveChangesAsync();
        }

        public async Task DeleteDiscount(Discount discount)
        {
            dbContext.Remove(discount);
            await dbContext.SaveChangesAsync();
        }
    }
}


