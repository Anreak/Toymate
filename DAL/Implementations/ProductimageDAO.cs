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

        public async Task<uint> GetMaxOrders(uint productId)
        {
            var maxOrder =await  dbContext.Productimages
                .Where(i => i.ProductId == productId)
                .MaxAsync(i => (uint?)i.DisplayOrder) ?? 0;
            return maxOrder;
        }

        public async Task<int> GetCount(uint productId)
        {
            return await dbContext.Productimages.CountAsync(i => i.ProductId == productId);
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


