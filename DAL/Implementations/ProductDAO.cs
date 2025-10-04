using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class ProductDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Product> GetProducts()
        {
            return dbContext.Products.Include("Category").Include("Collections");
        }

        public async Task<Product?> GetProductById(uint productId)
        {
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
