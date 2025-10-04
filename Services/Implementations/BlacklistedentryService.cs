using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.BlacklistedentryDtos;

namespace Services.Implementations
{
    public class BlacklistedentryService : IBlacklistedentryService
    {
        private readonly BlacklistedentryDAO _dao;

        public BlacklistedentryService(BlacklistedentryDAO dao)
        {
            _dao = dao;
        }

        public IQueryable<Blacklistedentry> GetAll()
        {
            return _dao.GetAll();
        }

        public async Task<BaseResponseDto> GetById(uint id)
        {
            var response = new BaseResponseDto();
            response.Data = await _dao.GetById(id);
            response.Result = response.Data == null ? ResultValue.NoData : ResultValue.Success;
            return response;
        }

        public async Task<BaseResponseDto> Insert(BlacklistedentryInsertDto entity)
        {
            var response = new BaseResponseDto();
            var newE = new Blacklistedentry
            {
                Reason = entity.Reason,
                EntryType = entity.EntryType,
                AddedAt = DateTime.UtcNow,
                Value = entity.Value
            };
            try
            {
                response.Result = await _dao.Insert(newE) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            }
            catch (Exception)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }
            return response;
        }

        public async Task<BaseResponseDto> Update(BlacklistedentryUpdateDto entity)
        {
            var baseResponseDto = new BaseResponseDto();
            var convertedEntity = AutoMapperConfig.Mapper.Map<Blacklistedentry>(entity);
            try
            {
                var existing = await _dao.GetById(entity.Id);
                if (existing == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                    return baseResponseDto;
                }
                convertedEntity.AddedAt = existing.AddedAt;
                baseResponseDto.Result = await _dao.Update(convertedEntity) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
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

        public async Task<BaseResponseDto> Delete(uint id)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                var category = await _dao.GetById(id);
                if (category != null)
                {
                    int affectedRow = await _dao.Delete(category);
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
