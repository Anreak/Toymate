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
        private readonly ValidationUtils _validator;

        public ProductCollectionService(ProductcollectionDAO collectionDAO, MarketplaceDbContext dbContext, ValidationUtils validator)
        {
            _collectionDAO = collectionDAO;
            _validator = validator;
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
                if (!await _validator.EnsureSellerExists(entity.SellerId, baseResponseDto)) return baseResponseDto;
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
                if (!await _validator.EnsureSellerExists(entity.SellerId, baseResponseDto)) return baseResponseDto;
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


