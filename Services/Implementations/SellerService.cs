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
using Shared.Dtos.AuthenticationDtos.InDto;
using Shared.Dtos.ProductDtos.OutDto;
using CloudinaryDotNet;
using Shared.Dtos.AuthenticationDtos.OutDto;

namespace Services.Implementations
{
    public class SellerService(UseraddressDAO useraddressDAO, ProvinceDAO provinceDAO,
        DistrictDAO districtDAO, WardDAO wardDAO, UserDAO userDAO, SellerDAO sellerDAO,
        ProductDAO productDAO, SellerdetailDAO sellerdetailDAO, SellerfinancialDAO sellerfinancialDAO,
        IImageService imageService, Cloudinary cloudinary, ITokenService tokenService, RoleDao roleDao) : ISellerService
    {

        private readonly UseraddressDAO _useraddressDAO = useraddressDAO;
        private readonly ProvinceDAO _provinceDAO = provinceDAO;
        private readonly DistrictDAO _districtDAO = districtDAO;
        private readonly RoleDao _roleDao = roleDao;
        private readonly WardDAO _wardDAO = wardDAO;
        private readonly UserDAO _userDAO = userDAO;
        private readonly SellerDAO _sellerDao = sellerDAO;
        private readonly ProductDAO _productDAO = productDAO;
        private readonly SellerdetailDAO _sellerdetailDAO = sellerdetailDAO;
        private readonly SellerfinancialDAO _sellerfinancialDAO = sellerfinancialDAO;
        private readonly IImageService _imageService = imageService;
        private readonly ITokenService _tokenService = tokenService;
        private readonly Cloudinary _cloudinary = cloudinary;


        #region Staff/Manage
        public async Task<BaseResponseDto> VerifySeller(string sellerId, uint state)
        {
            var response = new BaseResponseDto();
            try
            {
                var sellerDetail = await _sellerDao.GetById(uint.Parse(sellerId), true);
                if (sellerDetail == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người bán";
                    return response;
                }
                if (sellerDetail.Sellerdetail == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy thông tin chi tiết người bán";
                    return response;
                }
                if (state != SellerIsVerifiedState.Verified && state != SellerIsVerifiedState.Rejected)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Trạng thái không hợp lệ";
                    return response;
                }
                if (sellerDetail.Sellerdetail.IsVerified != SellerIsVerifiedState.Pending)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Người bán không ở trạng thái chờ duyệt";
                    return response;
                }
                sellerDetail.Sellerdetail.IsVerified = state;
                var user = await _userDAO.GetUserById(sellerDetail.UserId);
                if (user == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Tài khoản không tồn tại";
                    return response;
                }    
                user.IsActive = true;
                await _userDAO.UpdateUser(user);
                var result = await _sellerdetailDAO.Update(sellerDetail.Sellerdetail);
                if (result == 0)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = "Không có cột nào thay đổi";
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

        public BaseResponseDto GetAllSellers(int pageNumber, int pageSize, bool getPendingVerified = false)
        {
            // Ensure pageNumber is at least 1 and pageSize is positive
            pageNumber = pageNumber < 1 ? 1 : pageNumber;
            pageSize = pageSize < 1 ? 10 : pageSize; // Default to 10 if invalid

            var response = new BaseResponseDto();
            try
            {
                IEnumerable<Seller> sellersQuery;
                if (getPendingVerified)
                {
                    sellersQuery = _sellerDao.GetAllSellers(true)
                        .Where(s => s.Sellerdetail != null && s.Sellerdetail.IsVerified == SellerIsVerifiedState.Pending);
                }
                else
                {
                    sellersQuery = _sellerDao.GetAllSellers(true);
                }

                var totalCount = sellersQuery.Count();

                if (totalCount == 0)
                {
                    response.Result = ResultValue.NoData;
                    response.Message = "Không tìm thấy người bán nào";
                    response.Data = new List<SellerOutDto>();
                    return response;
                }

                var pagedSellers = sellersQuery
                    .Skip((pageNumber - 1) * pageSize) 
                    .Take(pageSize)                   
                    .ToList();

                // 4. Map the paged results to the DTO
                var result = pagedSellers.Select(seller => new SellerOutDto
                {
                    Description = seller.Description,
                    Id = seller.Id,
                    IsVerified = seller.Sellerdetail?.IsVerified ?? 0,
                    ReceiptEmail = seller.ReceiptEmail,
                    ShopName = seller.ShopName,
                    UserId = seller.UserId,
                    CreatedAt = seller.CreatedAt,
                }).ToList();

                // 5. Update the response DTO
                response.Data = result;
                response.Result = ResultValue.Success;
            }
            catch (Exception ex)
            {

                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
                response.Data = new List<SellerOutDto>();
            }
            return response;
        }

        public async Task<BaseResponseDto> GetDetailedSeller(string sellerId)
        {
            var response = new BaseResponseDto();
            try
            {
                var sellerDetail = await _sellerDao.GetById(uint.Parse(sellerId), true, true, true);
                if (sellerDetail == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người bán";
                    return response;
                }
                if (sellerDetail.Sellerdetail?.BusinessAddressId == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy thông tin chi tiết người bán";
                    return response;
                }
                var ua = await _useraddressDAO.GetById(sellerDetail.Sellerdetail?.BusinessAddressId ?? 0);
                var result = new DetailedSellerOutDto
                {
                    Description = sellerDetail.Description,
                    Id = sellerDetail.Id,
                    IsVerified = sellerDetail.Sellerdetail?.IsVerified ?? 0,
                    ReceiptEmail = sellerDetail.ReceiptEmail,
                    ShopName = sellerDetail.ShopName,
                    CreatedAt = sellerDetail.CreatedAt,
                    BankCode = sellerDetail.Sellerdetail?.BankCode,
                    BankAccountNumber = sellerDetail.Sellerdetail?.BankAccountNumber,
                    UserId = sellerDetail.UserId,
                    BusinessAddress = ua != null ?
                    new UserAddressOutDto
                    {
                        AddressId = ua.Id,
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
                    }
                     : null,
                    CurrentBalance = sellerDetail.Sellerfinancial?.CurrentBalance ?? 0,
                    YtdRevenue = sellerDetail.Sellerfinancial?.YtdRevenue ?? 0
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

        public async Task<BaseResponseDto> GetSellerVerifiedRequest(string sellerId)
        {

            var response = new BaseResponseDto();
            try
            {
                var sellerDetail = await _sellerDao.GetById(uint.Parse(sellerId), true, true, true);
                if (sellerDetail == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người bán";
                    return response;
                }
                if (sellerDetail.Sellerdetail?.BusinessAddressId == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy địa chỉ người bán";
                    return response;
                }
                var ua = await _useraddressDAO.GetById(sellerDetail.Sellerdetail?.BusinessAddressId ?? 0);
                var result = new VerifySellerOutDto
                {
                    Id = uint.Parse(sellerId),
                    BankAccountNumber = sellerDetail.Sellerdetail?.BankAccountNumber,
                    BankCode = sellerDetail.Sellerdetail?.BankCode,
                    CitizenIdBackUrl = sellerDetail.Sellerdetail?.CitizenIdBackUrl,
                    CitizenIdFrontUrl = sellerDetail.Sellerdetail?.CitizenIdFrontUrl,
                    CitizenIdNumber = sellerDetail.Sellerdetail?.CitizenIdNumber,
                    ShopName = sellerDetail.ShopName,
                    UserId = sellerDetail.UserId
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
        #endregion

        public async Task<BaseResponseDto> SellerRequestVerified(string sellerId)
        {
            var response = new BaseResponseDto();
            try
            {
                var sellerDetail = await _sellerDao.GetById(uint.Parse(sellerId), true);
                if (sellerDetail == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người bán";
                    return response;
                }
                if (sellerDetail.Sellerdetail == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy thông tin chi tiết người bán";
                    return response;
                }
                if (sellerDetail.Sellerdetail.IsVerified != SellerIsVerifiedState.Unverified && sellerDetail.Sellerdetail.IsVerified != SellerIsVerifiedState.Rejected)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Người bán đã được xác thực";
                    return response;
                }
                if (string.IsNullOrEmpty(sellerDetail.Sellerdetail.CitizenIdFrontUrl) ||
                    string.IsNullOrEmpty(sellerDetail.Sellerdetail.CitizenIdBackUrl) ||
                    string.IsNullOrEmpty(sellerDetail.Sellerdetail.CitizenIdNumber))
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Vui lòng tải lên thông tin CCCD";
                    return response;
                }
                if (string.IsNullOrEmpty(sellerDetail.Sellerdetail.BankAccountNumber) || string.IsNullOrEmpty(sellerDetail.Sellerdetail.BankCode))
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Vui lòng cung cấp đầy đủ họ tên";
                    return response;
                }
                if (string.IsNullOrEmpty(sellerDetail.Sellerdetail.CitizenIdNumber))
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Vui lòng cung cấp số CCCD";
                    return response;
                }
                sellerDetail.Sellerdetail.IsVerified = SellerIsVerifiedState.Pending; // Pending
                var result = await _sellerdetailDAO.Update(sellerDetail.Sellerdetail);
                if (result == 0)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = "Không có cột nào thay đổi";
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

        public async Task<BaseResponseDto> AlterInformationBank(SellerSecuredDto dto, string sellerId)
        {
            var response = new BaseResponseDto();
            try
            {
                var sellerDetail = await _sellerDao.GetById(uint.Parse(sellerId), true);
                var user = await _userDAO.GetUserById(sellerDetail.UserId, false);
                if (user == null || !AuthService.VerifyHashedPassword(dto.Password, user.PasswordHash, user.PasswordSalt))
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Sai mật khẩu";
                    return response;
                }
                if (sellerDetail == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người bán";
                    return response;
                }
                if (sellerDetail.Sellerdetail == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy thông tin chi tiết người bán";
                    return response;
                }
                if (string.IsNullOrEmpty(dto.BankAccountNumber) || string.IsNullOrEmpty(dto.BankCode))
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Vui lòng cung cấp đầy đủ thông tin";
                    return response;
                }
                sellerDetail.Sellerdetail.BankAccountNumber = dto.BankAccountNumber;
                sellerDetail.Sellerdetail.BankCode = dto.BankCode;
                sellerDetail.Sellerdetail.CitizenIdNumber = dto.CitizenIdNumber;
                var result = await _sellerdetailDAO.Update(sellerDetail.Sellerdetail);
                if (result == 0)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = "Không có cột nào thay đổi";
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

        public async Task<BaseResponseDto> AddUserID(
            Stream fileStream,
            string fileName,
            string contentType,
            bool front,
            string sellerId)
        {
            var response = new BaseResponseDto();
            try
            {
                var sellerDetail = await _sellerDao.GetById(uint.Parse(sellerId), true);
                var oldImage = front ? sellerDetail.Sellerdetail.CitizenIdFrontUrl : sellerDetail.Sellerdetail.CitizenIdBackUrl;
                if (oldImage != null)
                {
                    var res = await _imageService.DeleteEncryptedImageAsync(oldImage);
                    if (res.Result != ResultValue.Success)
                    {
                        return res;
                    }
                }
                if (sellerDetail == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người bán";
                    return response;
                }
                if (fileStream == null || fileStream.Length == 0)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "File trống";
                    return response;
                }
                var pathResponse = await _imageService.SetEncryptedImageAsync(fileStream, fileName, contentType);
                if (pathResponse.Message != null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = pathResponse.Message;
                    return response;
                }

                if (sellerDetail.Sellerdetail != null)
                {
                    if (front)
                    {
                        sellerDetail.Sellerdetail.CitizenIdFrontUrl = pathResponse.Data.ToString();
                    }
                    else
                    {
                        sellerDetail.Sellerdetail.CitizenIdBackUrl = pathResponse.Data.ToString();
                    }
                }
                var result = await _sellerdetailDAO.Update(sellerDetail.Sellerdetail);
                if (result == 0)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = "Không có cột nào thay đổi";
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

        public async Task<BaseResponseDto> GetSeller(uint sellerId)
        {
            var response = new BaseResponseDto();
            try
            {
                var sellerDetail = await _sellerDao.GetById(sellerId, true, false, true);
                if (sellerDetail == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người bán";
                    return response;
                }
                var ua = await _useraddressDAO.GetById(sellerDetail.Sellerdetail.BusinessAddressId ?? 0);

                var result = new SellerByIdOutDto
                {
                    Description = sellerDetail.Description,
                    Id = sellerDetail.Id,
                    IsVerified = sellerDetail.Sellerdetail?.IsVerified ?? 0,
                    ShopName = sellerDetail.ShopName,
                    CreatedAt = sellerDetail.CreatedAt,
                    UserId = sellerDetail.UserId,
                    BankAccountNumber = sellerDetail.Sellerdetail?.BankAccountNumber,
                    BankCode = sellerDetail.Sellerdetail?.BankCode,
                    CitizenIdNumber = sellerDetail.Sellerdetail?.CitizenIdNumber,
                    BusinessAddress = ua != null ?
                    new UserAddressOutDto
                    {
                        AddressId = ua.Id,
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
                    }
                     : null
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
                    Message = "ID người dùng không hợp lệ"
                };
                return response;
            }
            try
            {
                if (await _userDAO.GetUserById(id, true) == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người dùng";
                    return response;
                }
                var entity = await _sellerDao.GetByUserId(id, false, true);
                if (entity == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người bán";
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
                    Message = "ID người dùng không hợp lệ"
                };
                return response;
            }
            try
            {
                if (await _userDAO.GetUserById(id, true) == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người dùng";
                    return response;
                }
                var entity = await _sellerDao.GetByUserId(id, true);
                if (entity == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người bán";
                    return response;
                }
                entity.Description = dto.Description ?? entity.Description;
                entity.ShopName = dto.ShopName ?? entity.ShopName;
                entity.ReceiptEmail = dto.ReceiptEmail ?? entity.ReceiptEmail;
                var result = await _sellerDao.Update(entity);
                if (result == 0)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = "Không có cột nào thay đổi";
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
                    Message = "ID của người dùng không hợp lệ"
                };
                return response;
            }

            try
            {
                var user = await _userDAO.GetUserById(id, true,true);
                if (user == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người dùng";
                    return response;
                }
                if (user.Seller != null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Người dùng đã là người bán";
                    return response;
                }
                if (entity.ReceiptEmail == null) entity.ReceiptEmail = user.Email;
                var newSeller = new Seller()
                {
                    UserId = id,
                    ShopName = entity.ShopName,
                    CreatedAt = DateTime.Now,
                    Description = entity.Description,
                    ReceiptEmail = entity.ReceiptEmail,
                };
                if (await _sellerDao.Insert(newSeller) == 0)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = "Không có cột nào thay đổi";
                    return response;
                }
                var newDetail = new Sellerdetail()
                {
                    SellerId = newSeller.Id,
                    SellerType = SellerTypes.INDIVIDUAL,
                    IsVerified = 0,
                };
                if (await _sellerdetailDAO.Insert(newDetail) == 0)
                {
                    response.Result = ResultValue.NoColumnChanged;
                    response.Message = "Không có cột nào thay đổi";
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
                    response.Message = "Không có cột nào thay đổi";
                    return response;
                }
                response.Result = ResultValue.Success;
                var role = await _roleDao.GetRoleById(user.Roles.First().Id);
                if(role.Name != RoleConstant.User)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Role không được phép thay đổi";
                    return response;
                }
                Role? SellerRole = await _roleDao.GetRoleByName(RoleConstant.Seller);
                if (SellerRole == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Role Seller không tồn tại trong hệ thống";
                    return response;
                }
                user.Roles.Clear();
                user.Roles.Add(SellerRole);
                await _userDAO.UpdateUser(user);
                var sellerDetail = await _sellerDao.GetByUserId(user.Id, true);
                var token = _tokenService.CreateToken(user);
                response.Data = new LoginResponseDto()
                {
                    Role = user.Roles.First().Name,
                    Token = token,
                    UserId = user.Id,
                    IsSellerVerified = sellerDetail != null ? sellerDetail.Sellerdetail != null ? sellerDetail.Sellerdetail.IsVerified : null : null
                }; 
                response.Result = ResultValue.Success;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }

            return response;

        }

        public async Task<BaseResponseDto> GetAllProductsForSeller(string sellerId)
        {
            var response = new BaseResponseDto();

            if (string.IsNullOrEmpty(sellerId) || !uint.TryParse(sellerId, out uint sellerIdNum))
            {
                response.Result = ResultValue.Unauthorized;
                response.Message = "ID người bán không hợp lệ";
                return response;
            }

            try
            {
                if (await _sellerDao.GetById(sellerIdNum) == null)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người bán";
                    return response;
                }
                var prods = _productDAO.GetProducts(sellerIdNum);
                prods = prods.Where(a => !a.IsBanned);
                response.Result = prods == null ? ResultValue.NoData : ResultValue.Success;
                response.Data = prods.Select(a =>new ProductSellerOutDto
                {
                    CategoryId = a.CategoryId,
                    CategoryName = a.Category.Name,
                    Description = a.Description,
                    Id = a.Id,
                    Price = a.Price,
                    Quantity = a.Quantity,
                    Name = a.Name,
                    CreatedAt = a.CreatedAt,
                    SoldItem = a.SoldItem,
                    Weight = a.Weight,
                    IsAvailable = a.IsAvailable,
                    Images = a.Productimages.Select(img => new ProductImagesOutDto
                    {
                        Id = img.Id,
                        ImageUrl = ImageUrlHelper.GetCloudinaryImageUrl(_cloudinary, img.ImageUrl),
                        DisplayOrder = img.DisplayOrder
                    }).ToList()
                });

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
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = ErrorMessage.InvalidInput;
                    return baseResponseDto;
                }
                var user = await _userDAO.GetUserById(userAddressInDto.UserId, true);
                if (user.Seller == null)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "Người dùng không phải là người bán.";
                    return baseResponseDto;
                }

                var seller = await _sellerDao.GetByUserId(userAddressInDto.UserId, true);
                if (seller.Sellerdetail?.BusinessAddressId != null)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "Người bán đã có địa chỉ kinh doanh.";
                    return baseResponseDto;
                }
                var entity = new Useraddress
                {
                    AddressLine = userAddressInDto.AddressLine,
                    DistrictId = userAddressInDto.DistrictId,
                    ProvinceId = userAddressInDto.ProvinceId,
                    UserId = userAddressInDto.UserId,
                    WardId = userAddressInDto.WardId,
                    IsDefault = userAddressInDto.IsDefault,
                    RecipientName = userAddressInDto.RecipientName,
                    RecipientPhoneNumber = userAddressInDto.RecipientPhoneNumber

                };
                entity.AddressType = AddressType.Business;
                if (user.PhoneNumber == null && entity.RecipientPhoneNumber == null)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "Số điện thoại là bắt buộc.";
                    return baseResponseDto;
                }
                entity.RecipientPhoneNumber ??= user.PhoneNumber;
                entity.RecipientName ??= user.UserName;

                int affectedRow = await _useraddressDAO.Insert(entity);
                if (affectedRow == 0)
                {
                    baseResponseDto.Result = ResultValue.NoColumnChanged;
                    baseResponseDto.Message = "Hệ thống gặp sự cố";
                    return baseResponseDto;
                }
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
                var detail = seller.Sellerdetail;
                detail.BusinessAddressId = entity.Id;
                int res = await _sellerdetailDAO.Update(detail);
                if (res == 0)
                {
                    baseResponseDto.Result = ResultValue.NoColumnChanged;
                    baseResponseDto.Message = "Hệ thống gặp sự cố";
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
        public async Task<BaseResponseDto> UpdateSellerAddress(UserAddressDto userAddressInDto)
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
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = ErrorMessage.InvalidInput;
                    return baseResponseDto;
                }
                var user = await _userDAO.GetUserById(userAddressInDto.UserId, true);
                if (user.Seller == null)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "Người dùng không phải là người bán.";
                    return baseResponseDto;
                }

                var seller = await _sellerDao.GetByUserId(userAddressInDto.UserId, true);
                Useraddress useraddress = await _useraddressDAO.GetById(seller.Sellerdetail.BusinessAddressId ?? 0);
                if (useraddress == null)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "Không tìm thấy địa chỉ kinh doanh.";
                    return baseResponseDto;
                }
                if (user.PhoneNumber == null && useraddress.RecipientPhoneNumber == null)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "Số điện thoại là bắt buộc.";
                    return baseResponseDto;
                }
                useraddress.AddressType = AddressType.Business;
                useraddress.RecipientPhoneNumber ??= user.PhoneNumber;
                useraddress.RecipientName ??= user.UserName;
                useraddress.AddressLine = userAddressInDto.AddressLine;
                useraddress.DistrictId = userAddressInDto.DistrictId;
                useraddress.ProvinceId = userAddressInDto.ProvinceId;
                useraddress.WardId = userAddressInDto.WardId;
                useraddress.IsDefault = userAddressInDto.IsDefault;
                useraddress.RecipientName = userAddressInDto.RecipientName;
                useraddress.RecipientPhoneNumber = userAddressInDto.RecipientPhoneNumber;

                int affectedRow = await _useraddressDAO.Update(useraddress);
                if (affectedRow == 0)
                {
                    baseResponseDto.Result = ResultValue.NoColumnChanged;
                    baseResponseDto.Message = "Hệ thống gặp sự cố";
                    return baseResponseDto;
                }
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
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
                baseResponseDto.Message = "Không tìm thấy người dùng.";
                return false;
            }

            if (await _sellerDao.GetByUserId(userId) == null)
            {
                baseResponseDto.Result = ResultValue.NoData;
                baseResponseDto.Message = "Người dùng không phải là người bán.";
                return false;
            }

            // Validate ProvinceId
            if (await _provinceDAO.GetById(provinceId) == null)
            {
                baseResponseDto.Result = ResultValue.NoData;
                baseResponseDto.Message = "Không tìm thấy tỉnh/thành phố.";
                return false;
            }

            // Validate DistrictId
            if (await _districtDAO.GetById(districtId) == null)
            {
                baseResponseDto.Result = ResultValue.NoData;
                baseResponseDto.Message = "Không tìm thấy quận/huyện.";
                return false;
            }

            // Validate WardId
            if (await _wardDAO.GetById(wardId) == null)
            {
                baseResponseDto.Result = ResultValue.NoData;
                baseResponseDto.Message = "Không tìm thấy phường/xã.";
                return false;
            }
            return true;
        }

    }
}
