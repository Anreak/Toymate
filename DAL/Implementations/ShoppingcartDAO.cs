using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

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

        public async Task<int> Delete(Shoppingcart entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
