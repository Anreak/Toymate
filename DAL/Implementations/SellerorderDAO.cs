using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class SellerorderDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Sellerorder> GetAll()
        {
            return dbContext.Sellerorders;
        }

        public async Task<Sellerorder?> GetById(uint id, bool getParentOrder = false)
        {
            if(getParentOrder)
            {
                return await dbContext.Sellerorders.Include(s => s.ParentOrder).FirstOrDefaultAsync(e => e.Id == id);
            }
            return await dbContext.Sellerorders.FirstOrDefaultAsync(e => e.Id == id);
        }

        public IQueryable<Sellerorder?> GetSellerOrdersBySellerId(uint id)
        {
            return dbContext.Sellerorders.Include(a => a.Orderitems).ThenInclude(o => o.Product).Include(s=>s.Shipment).Where(e => e.SellerId == id);
        }

        public async Task<Sellerorder?> GetBySellerId(uint sellerId)
        {
            return await dbContext.Sellerorders.FirstOrDefaultAsync(e => e.SellerId == sellerId);
        }

        public async Task<int> Update(Sellerorder entity)
        {
            dbContext.Attach(entity);
            dbContext.Entry(entity).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Sellerorder entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Sellerorder entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
