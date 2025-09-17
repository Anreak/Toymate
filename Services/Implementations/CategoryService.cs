using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Services.Utils;
using Shared.Dtos.CategoryDtos.InDto;

namespace Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly CategoryDAO _categoryDAO;

        public CategoryService(CategoryDAO categoryDAO)
        {
            _categoryDAO = categoryDAO;
        }

        public IQueryable<Category> GetAllCategories()
        {
            return _categoryDAO.GetAllCategories();
        }

        public async Task<Category?> GetCategoryById(int categoryId)
        {
            return await _categoryDAO.GetCategoryById(categoryId);
        }

        public async Task InsertCategory(InsertCategoryInDto categoryDto)
        {
            var category = AutoMapperConfig.Mapper.Map<Category>(categoryDto);
            await _categoryDAO.InsertCategory(category);
        }

        public async Task UpdateCategory(UpdateCategoryInDto categoryDto)
        {
            var category = AutoMapperConfig.Mapper.Map<Category>(categoryDto);
            await _categoryDAO.UpdateCategory(category);
        }

        public async Task DeleteCategory(int categoryId)
        {
            var category = await _categoryDAO.GetCategoryById(categoryId);
            if (category != null)
            {
                await _categoryDAO.DeleteCategory(category);
            }
        }
    }
}


