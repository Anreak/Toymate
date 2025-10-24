using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.CategoryDtos.InDto;
using Shared.Dtos.CategoryDtos.OutDto;

namespace Services.Interfaces
{
    public interface ICategoryService
    {
        IQueryable<CategoryOutDto> GetAllCategories();
        Task<BaseResponseDto> GetCategoryById(uint categoryId);
        Task<BaseResponseDto> InsertCategory(InsertCategoryInDto category);
        Task<BaseResponseDto> UpdateCategory(UpdateCategoryInDto category);
        Task<BaseResponseDto> DeleteCategory(uint categoryId);
    }
}


