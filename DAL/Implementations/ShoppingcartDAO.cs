using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class ShoppingcartDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Shoppingcart> GetAll()
        {
            return dbContext.Shoppingcarts;
        }

        public async Task<Shoppingcart?> GetById(uint id)
        {
            return await dbContext.Shoppingcarts.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Shoppingcart?> GetByUserId(Guid id, bool getCartItems = false, bool getProduct = false)
        {
            if (getCartItems)
            {
                return await dbContext.Shoppingcarts
                    .Include(c => c.Cartitems)
                    .FirstOrDefaultAsync(e => e.UserId == id);
            }
            if (getProduct)
            {
                return await dbContext.Shoppingcarts
                    .Include(c => c.Cartitems)
                    .ThenInclude(ci => ci.Product)
                    .FirstOrDefaultAsync(e => e.UserId == id);
            }

            return await dbContext.Shoppingcarts.FirstOrDefaultAsync(e => e.UserId == id);
        }

        public async Task<int> Update(Shoppingcart entity)
        {
            dbContext.Attach(entity);
            dbContext.Entry(entity).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Shoppingcart entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Clear(List<Cartitem> entity)
        {
            List<uint> itemIds = entity.Select(item => item.Id).ToList();

            int affectedRows = await dbContext.Cartitems
                .Where(item => itemIds.Contains(item.Id))
                .ExecuteDeleteAsync();
            foreach (var item in entity)
            {
                dbContext.Entry(item).State = Microsoft.EntityFrameworkCore.EntityState.Detached;
            }

            return affectedRows;
        }
    }
}
