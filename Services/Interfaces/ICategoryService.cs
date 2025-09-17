using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.CategoryDtos.InDto;

namespace Services.Interfaces
{
    public interface ICategoryService
    {
        IQueryable<Category> GetAllCategories();
        Task<BaseResponseDto> GetCategoryById(int categoryId);
        Task<BaseResponseDto> InsertCategory(InsertCategoryInDto category);
        Task<BaseResponseDto> UpdateCategory(UpdateCategoryInDto category);
        Task<BaseResponseDto> DeleteCategory(int categoryId);
    }
}


