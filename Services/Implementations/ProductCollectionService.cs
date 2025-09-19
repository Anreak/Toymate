using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.ProductCollectionDtos.InDto;

namespace Services.Implementations
{
    public class ProductCollectionService : IProductCollectionService
    {
        private readonly ProductcollectionDAO _collectionDAO;
        private readonly MarketplaceDbContext _dbContext;

        public ProductCollectionService(ProductcollectionDAO collectionDAO, MarketplaceDbContext dbContext)
        {
            _collectionDAO = collectionDAO;
            _dbContext = dbContext;
        }

        public IQueryable<Productcollection> GetAllCollections()
        {
            return _collectionDAO.GetAllCollections();
        }

        public async Task<BaseResponseDto> GetCollectionById(int id)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                baseResponseDto.Data = await _collectionDAO.GetCollectionById(id);
                baseResponseDto.Result = baseResponseDto.Data == null ? ResultValue.NoData : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ex.Message;
            }
            return baseResponseDto;
        }

        public IQueryable<Productcollection> GetCollectionsBySellerId(int sellerId)
        {
            return _collectionDAO.GetCollectionsBySellerId(sellerId);
        }

        public async Task<BaseResponseDto> InsertCollection(InsertProductCollectionInDto dto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            var entity = AutoMapperConfig.Mapper.Map<Productcollection>(dto);
            try
            {
                if (!await ValidateForeignKeys(entity, baseResponseDto)) return baseResponseDto;
                int affectedRow = await _collectionDAO.InsertCollection(entity);
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ex.Message;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> UpdateCollection(UpdateProductCollectionInDto dto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            var entity = AutoMapperConfig.Mapper.Map<Productcollection>(dto);
            try
            {
                if (_collectionDAO.GetCollectionById(entity.Id) == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                }
                if (!await ValidateForeignKeys(entity, baseResponseDto)) return baseResponseDto;
                int affectedRow = await _collectionDAO.UpdateCollection(entity);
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

        private async Task<bool> ValidateForeignKeys(Productcollection collection, BaseResponseDto baseResponseDto)
        {
            bool sellerExists = await _dbContext.Sellers.AnyAsync(s => s.Id == collection.SellerId);
            if (!sellerExists)
            {
                baseResponseDto.Result = ResultValue.NoData;
                baseResponseDto.Message = ErrorMessage.SellerNotFound;
                return false;
            }
            return true;
        }

        public async Task<BaseResponseDto> DeleteCollection(int id)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                var entity = await _collectionDAO.GetCollectionById(id);
                if (entity != null)
                {
                    int affectedRow = await _collectionDAO.DeleteCollection(entity);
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
    }
}


