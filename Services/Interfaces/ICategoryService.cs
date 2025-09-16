using DAL.Models;
using Shared.Dtos.CategoryDtos.InDto;

namespace Services.Interfaces
{
    public interface ICategoryService
    {
        IQueryable<Category> GetAllCategories();
        Task<Category?> GetCategoryById(int categoryId);
        Task InsertCategory(InsertCategoryInDto category);
        Task UpdateCategory(UpdateCategoryInDto category);
        Task DeleteCategory(int categoryId);
    }
}


