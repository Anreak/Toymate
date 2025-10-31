using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.CategoryDtos.InDto;
using Shared.Dtos.CategoryDtos.OutDto;

namespace Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly CategoryDAO _categoryDAO;

        public CategoryService(CategoryDAO categoryDAO)
        {
            _categoryDAO = categoryDAO;
        }

        public IQueryable<CategoryOutDto> GetAllCategories()
        {
            return _categoryDAO.GetAllCategories().Select(a=> new CategoryOutDto
            {
                Name = a.Name,
                Description = a.Description,
                ImageUrl = a.ImageUrl,
                Id = a.Id,
            });
        }

        public async Task<BaseResponseDto> GetCategoryById(uint categoryId)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                var entity =  (await _categoryDAO.GetCategoryById(categoryId));
                if (entity == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                    return baseResponseDto;
                }
                baseResponseDto.Data = new CategoryOutDto() {
                Id = entity.Id,
                Description = entity.Description,
                Name = entity.Name,
                ImageUrl = entity.ImageUrl,
                };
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
            try
            {
                var existing = await _categoryDAO.GetCategoryById(categoryDto.Id);
                if (existing == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                }
                var category = AutoMapperConfig.Mapper.Map(categoryDto,existing);
                int affectedRow = await _categoryDAO.UpdateCategory(existing);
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


