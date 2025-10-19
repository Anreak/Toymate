using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class ProductDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Product> GetProducts(uint? sellerId =null, bool getImages = false)
        {
            if (getImages)
            {
                if (sellerId.HasValue)
                {
                    return dbContext.Products.Include("Category").Include("Collections").Include("Productimages").Where(product => product.SellerId == sellerId.Value);
                }
                return dbContext.Products.Include("Category").Include("Collections").Include("Productimages");
            }
            if (sellerId.HasValue)
            {
                return dbContext.Products.Include("Category").Include("Collections").Where(product => product.SellerId == sellerId.Value);
            }
            return dbContext.Products.Include("Category").Include("Collections");
        }

        public async Task<Product?> GetProductById(uint productId, bool getImages = false)
        {
            if (getImages)
            {
                return await dbContext.Products
                    .Include("Productimages")
                    .FirstOrDefaultAsync(product => product.Id == productId);
            }
            return await dbContext.Products.FirstOrDefaultAsync(product => product.Id == productId);
        }

        public async Task<int> UpdateProduct(Product product)
        {
            dbContext.Attach(product);
            dbContext.Entry(product).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> InsertProduct(Product product)
        {
            dbContext.Add(product);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> DeleteProduct(Product product)
        {
            dbContext.Remove(product);
            return await dbContext.SaveChangesAsync();
        }
    }
}
