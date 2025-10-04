using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class CategoryDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Category> GetAllCategories()
        {
            return dbContext.Categories;
        }

        public async Task<Category?> GetCategoryById(uint categoryId)
        {
            return await dbContext.Categories.FirstOrDefaultAsync(c => c.Id == categoryId);
        }

        public async Task<int> InsertCategory(Category category)
        {
            dbContext.Add(category);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> UpdateCategory(Category category)
        {
            dbContext.Attach(category);
            dbContext.Entry(category).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> DeleteCategory(Category category)
        {
            dbContext.Remove(category);
            return await dbContext.SaveChangesAsync();
        }
    }
}


