using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class OrderDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Order> GetAll()
        {
            return dbContext.Orders;
        }

        public IQueryable<Order?> GetByUserId(Guid id)
        {
            return dbContext.Orders
            // Start by Including Sellerorders
            .Include(o => o.Sellerorders)
                // From Sellerorders, include Shipment
                .ThenInclude(s => s.Shipment)
            // Now, go back to Sellerorders (the *current* inclusion)
            // and start a *new* deep dive chain
            .Include(o => o.Sellerorders)
                .ThenInclude(s => s.Orderitems)
                    .ThenInclude(item => item.Product)
            .Where(e => e.UserId == id);
        }

        public async Task<Order?> GetByUserIdAndOrderId(Guid userId, uint orderId)
        {
            return await dbContext.Orders.Include(o => o.Sellerorders)
                .ThenInclude(a => a.Orderitems).ThenInclude(o => o.Product)
                .FirstOrDefaultAsync(e => e.UserId == userId && e.Id == orderId);
        }

        public async Task<Order?> GetByOrderIdAndSellerId(uint orderId, uint sellerId)
        {
            return await dbContext.Orders.Include(o => o.Sellerorders)
                .ThenInclude(a => a.Orderitems).ThenInclude(o => o.Product)
                .FirstOrDefaultAsync(e => e.Id == orderId && e.Sellerorders.Any(s => s.SellerId == sellerId));
        }



        public async Task<Order?> GetById(uint id)
        {
            return await dbContext.Orders.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<int> Update(Order entity)
        {
            dbContext.Update(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Order entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Order entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
