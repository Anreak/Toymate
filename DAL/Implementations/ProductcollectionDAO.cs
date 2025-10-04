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

        public async Task<Productcollection?> GetCollectionById(uint id)
        {
            return await dbContext.Productcollections.FirstOrDefaultAsync(c => c.Id == id);
        }

        public IQueryable<Productcollection> GetCollectionsBySellerId(int sellerId)
        {
            return dbContext.Productcollections.Where(c => c.SellerId == sellerId);
        }

        public async Task<int> InsertCollection(Productcollection collection)
        {
            dbContext.Add(collection);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> UpdateCollection(Productcollection collection)
        {
            dbContext.Attach(collection);
            dbContext.Entry(collection).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> DeleteCollection(Productcollection collection)
        {
            dbContext.Remove(collection);
            return await dbContext.SaveChangesAsync();
        }
    }
}


