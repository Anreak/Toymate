using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.ProductImageDtos.InDto;

namespace Services.Implementations
{
    public class ProductImageService : IProductImageService
    {
        private readonly ProductimageDAO _imageDAO;
        private readonly MarketplaceDbContext _dbContext;

        public ProductImageService(ProductimageDAO imageDAO, MarketplaceDbContext dbContext)
        {
            _imageDAO = imageDAO;
            _dbContext = dbContext;
        }

        public IQueryable<Productimage> GetAllImages()
        {
            return _imageDAO.GetAllImages();
        }

        public async Task<BaseResponseDto> GetImageById(int id)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                baseResponseDto.Data = await _imageDAO.GetImageById(id);
                baseResponseDto.Result = baseResponseDto.Data == null ? ResultValue.NoData : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ex.Message;
            }
            return baseResponseDto;
        }

        public IQueryable<Productimage> GetImagesByProductId(int productId)
        {
            return _imageDAO.GetImagesByProductId(productId);
        }

        public async Task<BaseResponseDto> InsertImage(InsertProductImageInDto dto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            var entity = AutoMapperConfig.Mapper.Map<Productimage>(dto);
            try
            {
                if (!await ValidateForeignKeys(entity, baseResponseDto)) return baseResponseDto;
                int affectedRow = await _imageDAO.InsertImage(entity);
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ex.Message;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> UpdateImage(UpdateProductImageInDto dto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            var entity = AutoMapperConfig.Mapper.Map<Productimage>(dto);
            try
            {
                if (await _imageDAO.GetImageById(entity.Id) == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                }
                if (!await ValidateForeignKeys(entity, baseResponseDto)) return baseResponseDto;
                int affectedRow = await _imageDAO.UpdateImage(entity);
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (DbUpdateException ex)
            {
                baseResponseDto.Result = ResultValue.ModificationError;
                baseResponseDto.Message = ex.Message;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ex.Message;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> DeleteImage(int id)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                var entity = await _imageDAO.GetImageById(id);
                if (entity != null)
                {
                    int affectedRow = await _imageDAO.DeleteImage(entity);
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
                baseResponseDto.Message = ex.Message;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ex.Message;
            }
            return baseResponseDto;
        }

        private async Task<bool> ValidateForeignKeys(Productimage image, BaseResponseDto baseResponseDto)
        {
            bool productExists = await _dbContext.Products.AnyAsync(p => p.Id == image.ProductId);
            if (!productExists)
            {
                baseResponseDto.Result = ResultValue.NoData;
                baseResponseDto.Message = ErrorMessage.ProductNotFound;
                return false;
            }
            return true;
        }
    }
}


