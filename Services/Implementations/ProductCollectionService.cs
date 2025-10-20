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

        public ProductCollectionService(ProductcollectionDAO collectionDAO)
        {
            _collectionDAO = collectionDAO;
        }

        public IQueryable<Productcollection> GetAllCollections()
        {
            return _collectionDAO.GetAllCollections();
        }

        public async Task<BaseResponseDto> GetCollectionById(uint id)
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
                baseResponseDto.Message = ErrorMessage.ServerError;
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
                    int affectedRow = await _collectionDAO.InsertCollection(entity);
                    baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
                }
                catch (Exception ex)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = ErrorMessage.ServerError;
                }
                return baseResponseDto;
            }

        public async Task<BaseResponseDto> UpdateCollection(UpdateProductCollectionInDto dto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                var existing = await _collectionDAO.GetCollectionById(dto.Id);   
                if (existing == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                }
                AutoMapperConfig.Mapper.Map(dto, existing);
                int affectedRow = await _collectionDAO.UpdateCollection(existing);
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

        

        public async Task<BaseResponseDto> DeleteCollection(uint id)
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


