using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class ProductcollectionDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Productcollection> GetAllCollections()
        {
            return dbContext.Productcollections;
        }

        public async Task<Productcollection?> GetCollectionById(int id)
        {
            return await dbContext.Productcollections.FirstOrDefaultAsync(c => c.Id == id);
        }

        public IQueryable<Productcollection> GetCollectionsBySellerId(int sellerId)
        {
            return dbContext.Productcollections.Where(c => c.SellerId == sellerId);
        }

        public async Task InsertCollection(Productcollection collection)
        {
            dbContext.Add(collection);
            await dbContext.SaveChangesAsync();
        }

        public async Task UpdateCollection(Productcollection collection)
        {
            dbContext.Attach(collection);
            dbContext.Entry(collection).State = EntityState.Modified;
            await dbContext.SaveChangesAsync();
        }

        public async Task DeleteCollection(Productcollection collection)
        {
            dbContext.Remove(collection);
            await dbContext.SaveChangesAsync();
        }
    }
}


