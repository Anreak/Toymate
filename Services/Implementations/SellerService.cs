using DAL.Models;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos.UserDtos;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Implementations;
using Shared.Dtos.SellerDtos;

namespace Services.Implementations
{
    public class SellerService(UseraddressDAO useraddressDAO, ProvinceDAO provinceDAO,
        DistrictDAO districtDAO, WardDAO wardDAO, UserDAO userDAO, SellerDAO sellerDAO,
        ProductDAO productDAO, SellerdetailDAO sellerdetailDAO, SellerfinancialDAO sellerfinancialDAO) : ISellerService
    {

        private readonly UseraddressDAO _useraddressDAO = useraddressDAO;
        private readonly ProvinceDAO _provinceDAO = provinceDAO;
        private readonly DistrictDAO _districtDAO = districtDAO;
        private readonly WardDAO _wardDAO = wardDAO;
        private readonly UserDAO _userDAO = userDAO;
        private readonly SellerDAO _sellerDao = sellerDAO;
        private readonly ProductDAO _productDAO = productDAO;
        private readonly SellerdetailDAO _sellerdetailDAO = sellerdetailDAO;
        private readonly SellerfinancialDAO _sellerfinancialDAO = sellerfinancialDAO;

        #region Manage

        #endregion

        public async Task<BaseResponseDto> GetSeller(string userId)
        {
            var response = new BaseResponseDto();

            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid id))
            {
                response = new BaseResponseDto()
                {
                    Result = ResultValue.Unauthorized,
                    Message = "Invalid user ID"
                };
                return response;
            }
            try
            {
                if (await _userDAO.GetUserById(id, true) == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "User not found";
                    return response;
                }
                var entity = await _sellerDao.GetByUserId(id,true);
                if (entity == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Seller not found";
                    return response;
                }
                var result = new SellerOutDto
                {
                    Description = entity.Description,
                    Id = entity.Id,
                    IsVerified = entity.Sellerdetail?.IsVerified ?? false,
                    ReceiptEmail = entity.ReceiptEmail,
                    ShopName = entity.ShopName
                };
                response.Data = result;
                response.Result = ResultValue.Success;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }

            return response;
        }


        public async Task<BaseResponseDto> GetSellerFinancial(string userId)
        {

            var response = new BaseResponseDto();

            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid id))
            {
                response = new BaseResponseDto()
                {
                    Result = ResultValue.Unauthorized,
                    Message = "Invalid user ID"
                };
                return response;
            }
            try
            {
                if (await _userDAO.GetUserById(id, true) == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "User not found";
                    return response;
                }
                var entity = await _sellerDao.GetByUserId(id, false, true);
                if (entity == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Seller not found";
                    return response;
                }
                var result = new SellerFinancialOutDto
                {
                    CurrentBalance = entity.Sellerfinancial?.CurrentBalance ?? 0,
                    LastUpdated = entity.Sellerfinancial?.LastUpdated ?? DateTime.MinValue,
                    YtdRevenue = entity.Sellerfinancial?.YtdRevenue ?? 0
                };
                response.Data = result;
                response.Result = ResultValue.Success;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }

            return response;
        }
        public async Task<BaseResponseDto> UpdateShopInformation(UpdateShopInformationDto dto, string userId)
        {
            var response = new BaseResponseDto();

            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid id))
            {
                response = new BaseResponseDto()
                {
                    Result = ResultValue.Unauthorized,
                    Message = "Invalid user ID"
                };
                return response;
            }
            try
            {
                if (await _userDAO.GetUserById(id, true) == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "User not found";
                    return response;
                }
                var entity = await _sellerDao.GetByUserId(id, true);
                if (entity == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Seller not found";
                    return response;
                }
                entity.Description = dto.Description ?? entity.Description;
                entity.ShopName = dto.ShopName ?? entity.ShopName;
                entity.ReceiptEmail = dto.ReceiptEmail ?? entity.ReceiptEmail;
                var result = await _sellerDao.Update(entity);
                if(result == 0)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = "No column changed";
                    return response;
                }
                response.Result = ResultValue.Success;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }

            return response;
        }


        public async Task<BaseResponseDto> CreateNewShop(InsertSellerDto entity, string userId)
        {
            var response = new BaseResponseDto();

            if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid id))
            {
                response = new BaseResponseDto()
                {
                    Result = ResultValue.Unauthorized,
                    Message = "Invalid user ID"
                };
                return response;
            }

            try
            {
                var user = await _userDAO.GetUserById(id, true);
                if (user == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "User not found";
                    return response;
                }
                if (user.Seller != null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "User is already a seller";
                    return response;
                }
                if (entity.ReceiptEmail == null) entity.ReceiptEmail = user.Email;
                var newSeller = new Seller()
                {
                    UserId = id,
                    ShopName = entity.ShopName,
                    CreatedAt = DateTime.UtcNow,
                    Description = entity.Description,
                    ReceiptEmail = entity.ReceiptEmail,
                };
                if (await _sellerDao.Insert(newSeller) == 0)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = "No column changed";
                    return response;
                }
                var newDetail = new Sellerdetail()
                {
                    SellerId = newSeller.Id,
                    SellerType = SellerTypes.INDIVIDUAL,
                    IsVerified = false,
                };
                if (await _sellerdetailDAO.Insert(newDetail) == 0)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = "No column changed";
                    return response;
                }
                var newFinancial = new Sellerfinancial()
                {
                    SellerId = newSeller.Id,
                    CurrentBalance = 0,
                    YtdRevenue = 0,
                    LastUpdated = DateTime.Now
                };
                if (await _sellerfinancialDAO.Insert(newFinancial) == 0)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = "No column changed";
                    return response;
                }
                response.Result = ResultValue.Success;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }

            return response;

        }

        public BaseResponseDto GetAllProductsForSeller(string sellerId)
        {
            var response = new BaseResponseDto();

            if (string.IsNullOrEmpty(sellerId) || !uint.TryParse(sellerId, out uint sellerIdNum))
            {
                response.Result = ResultValue.Unauthorized;
                response.Message = "Invalid seller ID";
                return response;
            }

            try
            {
                if (_sellerDao.GetById(sellerIdNum) == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Seller not found";
                    return response;
                }
                var prods = _productDAO.GetProducts(sellerIdNum);
                response.Result = prods == null ? ResultValue.NoData : ResultValue.Success;
                response.Data = prods;

            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }

            return response;
        }

        public async Task<BaseResponseDto> AddSellerAddress(UserAddressDto userAddressInDto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                if (userAddressInDto == null)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = ErrorMessage.InvalidInput;
                    return baseResponseDto;
                }
                if (!await ValidateUserAddress(baseResponseDto, userAddressInDto.UserId,
                    userAddressInDto.ProvinceId, userAddressInDto.DistrictId, userAddressInDto.WardId))
                {
                    return baseResponseDto;
                }
                var user = await _userDAO.GetUserById(userAddressInDto.UserId, true);
                if (user.Seller == null)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "User is not a seller.";
                    return baseResponseDto;
                }

                var seller = await _sellerDao.GetByUserId(userAddressInDto.UserId, true);
                if (seller.Sellerdetail?.BusinessAddressId != null)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "Seller already has a business address.";
                    return baseResponseDto;
                }
                var entity = AutoMapperConfig.Mapper.Map<Useraddress>(userAddressInDto);
                entity.AddressType = AddressType.Business;

                entity.RecipientPhoneNumber ??= user.PhoneNumber;
                entity.RecipientName ??= user.UserName;

                int affectedRow = await _useraddressDAO.Insert(entity);
                if (affectedRow == 0)
                {
                    baseResponseDto.Result = ResultValue.NoColumnChanged;
                    baseResponseDto.Message = "System have problem";
                    return baseResponseDto;
                }
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
                var detail = seller.Sellerdetail;
                detail.BusinessAddressId = entity.Id;
                int res = await _sellerdetailDAO.Update(detail);
                if (res == 0)
                {
                    baseResponseDto.Result = ResultValue.NoColumnChanged;
                    baseResponseDto.Message = "System have problem";
                    return baseResponseDto;
                }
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

            if (await _sellerDao.GetByUserId(userId) == null)
            {
                baseResponseDto.Result = ResultValue.NoData;
                baseResponseDto.Message = "User is not a seller.";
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
