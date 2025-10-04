using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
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

        public async Task<BaseResponseDto> GetCategoryById(uint categoryId)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                baseResponseDto.Data = await _categoryDAO.GetCategoryById(categoryId);
                baseResponseDto.Result = baseResponseDto.Data == null ? ResultValue.NoData : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> InsertCategory(InsertCategoryInDto categoryDto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            var category = AutoMapperConfig.Mapper.Map<Category>(categoryDto);
            try
            {
                int affectedRow = await _categoryDAO.InsertCategory(category);
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> UpdateCategory(UpdateCategoryInDto categoryDto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            var category = AutoMapperConfig.Mapper.Map<Category>(categoryDto);
            try
            {
                if (_categoryDAO.GetCategoryById(category.Id) == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                }
                int affectedRow = await _categoryDAO.UpdateCategory(category);
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (DbUpdateException ex)
            {
                baseResponseDto.Result = ResultValue.ModificationError;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> DeleteCategory(uint categoryId)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                var category = await _categoryDAO.GetCategoryById(categoryId);
                if (category != null)
                {
                    int affectedRow = await _categoryDAO.DeleteCategory(category);
                    baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
                }
                else
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                }
            }
            catch (DbUpdateException ex)
            {
                baseResponseDto.Result = ResultValue.ModificationError;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }
    }
}


