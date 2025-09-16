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

        public async Task<Productimage?> GetImageById(int id)
        {
            return await dbContext.Productimages.FirstOrDefaultAsync(i => i.Id == id);
        }

        public IQueryable<Productimage> GetImagesByProductId(int productId)
        {
            return dbContext.Productimages.Where(i => i.ProductId == productId);
        }

        public async Task InsertImage(Productimage image)
        {
            dbContext.Add(image);
            await dbContext.SaveChangesAsync();
        }

        public async Task UpdateImage(Productimage image)
        {
            dbContext.Attach(image);
            dbContext.Entry(image).State = EntityState.Modified;
            await dbContext.SaveChangesAsync();
        }

        public async Task DeleteImage(Productimage image)
        {
            dbContext.Remove(image);
            await dbContext.SaveChangesAsync();
        }
    }
}


