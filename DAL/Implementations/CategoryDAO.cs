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

        public async Task<Category?> GetCategoryById(int categoryId)
        {
            return await dbContext.Categories.FirstOrDefaultAsync(c => c.Id == categoryId);
        }

        public async Task InsertCategory(Category category)
        {
            dbContext.Add(category);
            await dbContext.SaveChangesAsync();
        }

        public async Task UpdateCategory(Category category)
        {
            dbContext.Attach(category);
            dbContext.Entry(category).State = EntityState.Modified;
            await dbContext.SaveChangesAsync();
        }

        public async Task DeleteCategory(Category category)
        {
            dbContext.Remove(category);
            await dbContext.SaveChangesAsync();
        }
    }
}


