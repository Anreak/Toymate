using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.UserDtos;

namespace Services.Implementations
{
    public class UserService(UseraddressDAO useraddressDAO, ProvinceDAO provinceDAO,
        DistrictDAO districtDAO, WardDAO wardDAO, UserDAO userDAO) : IUserService
    {
        private readonly UseraddressDAO _useraddressDAO = useraddressDAO;
        private readonly ProvinceDAO _provinceDAO = provinceDAO;
        private readonly DistrictDAO _districtDAO = districtDAO;
        private readonly WardDAO _wardDAO = wardDAO;
        private readonly UserDAO _userDAO = userDAO;

        public List<UserAddressOutDto> GetUserAddress(Guid userId)
        {
            try
            {
                var userAddresses = _useraddressDAO.GetByUserId(userId);
                return [.. userAddresses
                .Select(ua => new UserAddressOutDto
                {
                    AddressLine = ua.AddressLine,
                    DistrictId = ua.DistrictId,
                    DistrictName = ua.District.Name,
                    IsDefault = ua.IsDefault,
                    ProvinceName = ua.Province.Name,
                    ProvinceId = ua.ProvinceId,
                    RecipientName = ua.RecipientName,
                    RecipientPhoneNumber = ua.RecipientPhoneNumber,
                    WardId = ua.WardId,
                    WardName = ua.Ward.Name
                })];
            }
            catch (Exception ex)
            {
                // Log the exception (ex) as needed
                return [];
            }
        }

        public async Task<BaseResponseDto> AddUserAddress(UserAddressDto userAddressInDto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                if(!await ValidateUserAddress(baseResponseDto, userAddressInDto.UserId,
                    userAddressInDto.ProvinceId, userAddressInDto.DistrictId, userAddressInDto.WardId))
                {
                    return baseResponseDto;
                }
                if (userAddressInDto == null)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = ErrorMessage.InvalidInput;
                    return baseResponseDto;
                }
                var entity = AutoMapperConfig.Mapper.Map<Useraddress>(userAddressInDto);
                entity.AddressType = AddressType.Shipping;
                int affectedRow = await _useraddressDAO.Insert(entity);
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> UpdateUserAddress(UserAddressUpdateDto userAddressInDto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                if (!await ValidateUserAddress(baseResponseDto, userAddressInDto.UserId,
                    userAddressInDto.ProvinceId, userAddressInDto.DistrictId, userAddressInDto.WardId))
                {
                    return baseResponseDto;
                }
                var existingReview = await _useraddressDAO.GetById(userAddressInDto.Id);
                if (existingReview == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                }
                AutoMapperConfig.Mapper.Map(userAddressInDto, existingReview);
                int affectedRow = await _useraddressDAO.Update(existingReview);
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

        public async Task<BaseResponseDto> DeleteUserAddress(uint userAddressId)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                var entity = await _useraddressDAO.GetById(userAddressId);
                if (entity != null)
                {
                    int affectedRow = await _useraddressDAO.Delete(entity);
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

        private async Task<bool> ValidateUserAddress(BaseResponseDto baseResponseDto, Guid userId, uint provinceId,
            uint districtId, uint wardId)
        {
            // Validate UserId
            if (await _userDAO.GetUserById(userId) == null)
            {
                baseResponseDto.Result = ResultValue.NoData;
                baseResponseDto.Message = "User not found.";
                return false;
            }

            // Validate ProvinceId
            if (await _provinceDAO.GetById(provinceId) == null)
            {
                baseResponseDto.Result = ResultValue.NoData;
                baseResponseDto.Message = "Province not found.";
                return false;
            }

            // Validate DistrictId
            if (await _districtDAO.GetById(districtId) == null)
            {
                baseResponseDto.Result = ResultValue.NoData;
                baseResponseDto.Message = "District not found.";
                return false;
            }

            // Validate WardId
            if (await _wardDAO.GetById(wardId) == null)
            {
                baseResponseDto.Result = ResultValue.NoData;
                baseResponseDto.Message = "Ward not found.";
                return false;
            }
            return true;
        }
    }
}
