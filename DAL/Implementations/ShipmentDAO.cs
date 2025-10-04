using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class ShipmentDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Shipment> GetAll()
        {
            return dbContext.Shipments;
        }

        public async Task<Shipment?> GetById(uint id)
        {
            return await dbContext.Shipments.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<int> Update(Shipment entity)
        {
            dbContext.Attach(entity);
            dbContext.Entry(entity).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Shipment entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Shipment entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
