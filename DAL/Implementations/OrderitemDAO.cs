using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class OrderitemDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Orderitem> GetAll()
        {
            return dbContext.Orderitems;
        }

        public async Task<Orderitem?> GetById(uint id)
        {
            return await dbContext.Orderitems.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<int> Update(Orderitem entity)
        {
            dbContext.Attach(entity);
            dbContext.Entry(entity).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Orderitem entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Orderitem entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
