using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class SellerOrderDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<SellerOrder> GetAll()
        {
            return dbContext.SellerOrders;
        }

        public async Task<SellerOrder?> GetById(uint id, bool getParentOrder = false, bool getOrderItems = false, bool getShipments = false)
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

        public IQueryable<SellerOrder?> GetSellerOrdersBySellerId(uint id, bool getOrderItems = false)
        {
            if (getOrderItems)
            {
                return dbContext.SellerOrders.Include(a => a.Orderitems).ThenInclude(o => o.Product).Include(s => s.Shipment).Where(e => e.SellerId == id);
            }
            return dbContext.SellerOrders.Include(s => s.Shipment).Where(e => e.SellerId == id);
        }

        public Task<SellerOrder?> GetSellerOrdersById(uint id)
        {
            return dbContext.SellerOrders.Include(a => a.Orderitems).ThenInclude(o => o.Product).Include(s => s.Shipment).FirstOrDefaultAsync(e => e.Id == id);
        }

        public Task<SellerOrder?> GetSellerOrdersByIdAndUserId(uint id)
        {
            return dbContext.SellerOrders.FirstOrDefaultAsync(a=>a.Id ==id);
        }

        public async Task<IQueryable<SellerOrder?>> GetBySellerId(uint sellerId)
        {
            return dbContext.SellerOrders;
        }

        public async Task<int> Update(SellerOrder entity)
        {
            dbContext.Update(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(SellerOrder entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(SellerOrder entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
