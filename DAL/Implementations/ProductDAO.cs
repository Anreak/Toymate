using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class ProductDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Product> GetProducts(uint? sellerId = null, bool getImages = false)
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

        public async Task<Product?> GetProductById(uint productId, bool getImages = false, bool getCategory = false, bool getSeller = false)
        {
            var query = dbContext.Products.AsQueryable();
            if (getImages)
            {
                query = query.Include("Productimages");
            }
            if (getCategory)
            {
                query = query
                    .Include(a=>a.Category);
            }
            if (getSeller)
            {
                query = query.Include(a => a.Seller);
            }
            return await query.FirstOrDefaultAsync(product => product.Id == productId);
        }

        public async Task<int> UpdateProduct(Product product)
        {
            dbContext.Update(product);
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
