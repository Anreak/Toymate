using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.UserAddressDtos.InDto;

namespace Services.Implementations
{
    public class UserAddressService : IUserAddressService
    {
        private readonly UseraddressDAO _addressDAO;

        public UserAddressService(UseraddressDAO addressDAO)
        {
            _addressDAO = addressDAO;
        }

        public IQueryable<Useraddress> GetAllAddresses()
        {
            return _addressDAO.GetAllAddresses();
        }

        public async Task<BaseResponseDto> GetById(int id)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                baseResponseDto.Data = await _addressDAO.GetById(id);
                baseResponseDto.Result = baseResponseDto.Data == null ? ResultValue.NoData : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public IQueryable<Useraddress> GetByUserId(Guid userId)
        {
            return _addressDAO.GetByUserId(userId);
        }

        public async Task<BaseResponseDto> Insert(InsertUserAddressInDto dto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            var entity = AutoMapperConfig.Mapper.Map<Useraddress>(dto);
            try
            {
                int affectedRow = await _addressDAO.Insert(entity);
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> Update(UpdateUserAddressInDto dto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            var entity = AutoMapperConfig.Mapper.Map<Useraddress>(dto);
            try
            {
                if (await _addressDAO.GetById(entity.Id) == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                }
                int affectedRow = await _addressDAO.Update(entity);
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

        

        public async Task<BaseResponseDto> Delete(int id)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                var entity = await _addressDAO.GetById(id);
                if (entity != null)
                {
                    int affectedRow = await _addressDAO.Delete(entity);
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


