using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class SellerorderDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Sellerorder> GetAll()
        {
            return dbContext.SellerOrders;
        }

        public async Task<Sellerorder?> GetById(uint id, bool getParentOrder = false, bool getOrderItems = false, bool getShipments = false)
        {
            var query = dbContext.SellerOrders.AsQueryable();
            if (getParentOrder)
            {
                query = query.Include(s => s.ParentOrder).ThenInclude(a => a.ShippingAddress).ThenInclude(a => a.User);
            }
            if (getOrderItems)
            {
                query = query.Include(a => a.Orderitems).ThenInclude(o => o.Product);
            }
            if (getShipments)
            {
                query = query.Include(s => s.Shipment);
            }
            return await query.FirstOrDefaultAsync(e => e.Id == id);
        }

        public IQueryable<Sellerorder?> GetSellerOrdersBySellerId(uint id, bool getOrderItems = false)
        {
            if (getOrderItems)
            {
                return dbContext.SellerOrders.Include(a => a.Orderitems).ThenInclude(o => o.Product).Include(s => s.Shipment).Where(e => e.SellerId == id);
            }
            return dbContext.SellerOrders.Include(s => s.Shipment).Where(e => e.SellerId == id);
        }

        public Task<Sellerorder?> GetSellerOrdersById(uint id)
        {
            return dbContext.SellerOrders.Include(a => a.Orderitems).ThenInclude(o => o.Product).Include(s => s.Shipment).FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<IQueryable<Sellerorder?>> GetBySellerId(uint sellerId)
        {
            return dbContext.SellerOrders;
        }

        public async Task<int> Update(Sellerorder entity)
        {
            dbContext.Update(entity);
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
