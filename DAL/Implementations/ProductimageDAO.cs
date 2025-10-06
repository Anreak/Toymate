using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class ProductimageDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Productimage> GetAllImages()
        {
            return dbContext.Productimages;
        }

        public Task<uint> GetMaxOrders(uint productId)
        {
            return dbContext.Productimages.Where(p=>p.ProductId== productId).MaxAsync(a=>a.DisplayOrder);
        }

        public async Task<Productimage?> GetImageById(uint id)
        {
            return await dbContext.Productimages.FirstOrDefaultAsync(i => i.Id == id);
        }

        public IQueryable<Productimage> GetImagesByProductId(uint productId)
        {
            return dbContext.Productimages.Where(i => i.ProductId == productId);
        }

        public async Task<int> InsertImage(Productimage image)
        {
            dbContext.Add(image);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> UpdateImage(Productimage image)
        {
            dbContext.Attach(image);
            dbContext.Entry(image).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> DeleteImage(Productimage image)
        {
            dbContext.Remove(image);
            return await dbContext.SaveChangesAsync();
        }
    }
}


