using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.AuthenticationDtos.InDto;
using Shared.Dtos.UserDtos;
using System.Security.Cryptography;

namespace Services.Implementations
{
    public class UserService(UseraddressDAO useraddressDAO, ProvinceDAO provinceDAO,
        DistrictDAO districtDAO, WardDAO wardDAO, UserDAO userDAO, IAuthService authService) : IUserService
    {
        private readonly UseraddressDAO _useraddressDAO = useraddressDAO;
        private readonly ProvinceDAO _provinceDAO = provinceDAO;
        private readonly DistrictDAO _districtDAO = districtDAO;
        private readonly WardDAO _wardDAO = wardDAO;
        private readonly UserDAO _userDAO = userDAO;
        private readonly IAuthService _authService = authService;

        private const int Iterations = 1000000;
        private const int HashSize = 64;

        public List<UserAddressOutDto> GetUserAddress(Guid userId)
        {
            try
            {
                var userAddresses = _useraddressDAO.GetByUserId(userId);
                userAddresses = userAddresses.Where(ua => (ua.Status ?? Status.Active) == Status.Active);
                return [.. userAddresses
                .Select(ua => new UserAddressOutDto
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
                if (!await ValidateUserAddress(baseResponseDto, userAddressInDto.UserId,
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
                var entity = new Useraddress
                {
                    AddressLine = userAddressInDto.AddressLine,
                    DistrictId = userAddressInDto.DistrictId,
                    AddressType = AddressType.Shipping,
                    ProvinceId = userAddressInDto.ProvinceId,
                    UserId = userAddressInDto.UserId,
                    WardId = userAddressInDto.WardId,
                    IsDefault = userAddressInDto.IsDefault,
                    RecipientName = userAddressInDto.RecipientName,
                    RecipientPhoneNumber = userAddressInDto.RecipientPhoneNumber

                };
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
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "The Address is not validated";
                    return baseResponseDto;
                }
                var existingReview = await _useraddressDAO.GetById(userAddressInDto.Id);
                if (existingReview == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                    return baseResponseDto;
                }
                if (existingReview.UserId != userAddressInDto.UserId)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "You do not have permission to update this address.";
                    return baseResponseDto;
                }
                existingReview.AddressLine = userAddressInDto.AddressLine;
                existingReview.ProvinceId = userAddressInDto.ProvinceId;
                existingReview.DistrictId = userAddressInDto.DistrictId;
                existingReview.WardId = userAddressInDto.WardId;
                existingReview.IsDefault = userAddressInDto.IsDefault;
                existingReview.RecipientName = userAddressInDto.RecipientName;
                existingReview.RecipientPhoneNumber = userAddressInDto.RecipientPhoneNumber;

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
                    entity.Status = Status.Inactive;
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

        public async Task<BaseResponseDto> AddStaff(RegisterDto registerDto)
        {
            var baseResponseDto = new BaseResponseDto();
            try
            {
                if (registerDto == null)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = ErrorMessage.InvalidInput;
                    return baseResponseDto;
                }
                if (await _userDAO.GetUserByEmail(registerDto.Email) != null)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "Email is already in use.";
                    return baseResponseDto;
                }
                await _authService.AddUserAsync(registerDto.UserName, registerDto.Email, registerDto.Password, true);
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

        public async Task<BaseResponseDto> DeleteStaff(Guid userId)
        {
            var baseResponseDto = new BaseResponseDto();
            try
            {
                var user = await _userDAO.GetUserById(userId);
                if (user == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = "User not found.";
                    return baseResponseDto;
                }
                if (user.Roles.All(r => r.Name != RoleConstant.Staff))
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "User is not a staff member.";
                    return baseResponseDto;
                }
                await _userDAO.DeleteUser(user);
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

        public async Task<BaseResponseDto> UpdateStaff(RegisterDto registerDto)
        {
            var baseResponseDto = new BaseResponseDto();
            try
            {
                if (registerDto == null)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = ErrorMessage.InvalidInput;
                    return baseResponseDto;
                }
                var user = await _userDAO.GetUserByEmail(registerDto.Email);
                if (user == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = "User not found.";
                    return baseResponseDto;
                }
                if (user.Roles.All(r => r.Name != RoleConstant.Staff))
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "User is not a staff member.";
                    return baseResponseDto;
                }
                user.UserName = registerDto.UserName;
                CreatePasswordHash(registerDto.Password, out string hashed, out string salted);
                user.PasswordHash = hashed;
                user.PasswordSalt = salted;
                await _userDAO.UpdateUser(user);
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

        public BaseResponseDto GetAllUser()
        {
            var baseResponseDto = new BaseResponseDto();
            try
            {
                var users = _userDAO.GetAllUsers(true)
                    .Select(u => new UserOutDto
                    {
                        Id = u.Id,
                        UserName = u.UserName,
                        Email = u.Email,
                        Roles = u.Roles.Select(r => r.Name).ToList(),
                        IsBlacklisted = u.IsBlacklisted,
                        CreatedAt = u.CreatedAt,
                        IsActive = u.IsActive,
                        LastLogin = u.LastLogin
                    }).ToList();
                baseResponseDto.Data = users;
                baseResponseDto.Result = users.Count == 0 ? ResultValue.NoData : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public BaseResponseDto GetUserProfile(Guid userId)
        {
            var baseResponseDto = new BaseResponseDto();
            try
            {
                var user = _userDAO.GetUserById(userId).Result;
                if (user == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = "User not found.";
                    return baseResponseDto;
                }
                var userProfile = new UserOutDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    CreatedAt = user.CreatedAt,
                    IsActive = user.IsActive,
                    LastLogin = user.LastLogin,
                };
                baseResponseDto.Data = userProfile;
                baseResponseDto.Result = ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> BlackListUser(Guid userId)
        {
            var baseResponseDto = new BaseResponseDto();
            try
            {
                var user = await _userDAO.GetUserById(userId);
                if (user == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = "User not found.";
                    return baseResponseDto;
                }
                if (user.Roles.Any(r => r.Name == RoleConstant.Staff || r.Name == RoleConstant.Admin))
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "Cannot blacklist staff or admin users.";
                    return baseResponseDto;
                }
                user.IsBlacklisted = !user.IsBlacklisted;
                _userDAO.UpdateUser(user).Wait();
                baseResponseDto.Result = ResultValue.Success;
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

        public async Task<BaseResponseDto> UpdatePassword(UserPasswordChangeDto userAddressInDto, string userId)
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
                if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid userGuid))
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "Invalid user ID.";
                    return baseResponseDto;
                }
                var user = await _userDAO.GetUserById(userGuid);
                if (user == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = "User not found.";
                    return baseResponseDto;
                }
                // Verify current password
                if (!VerifyHashedPassword(userAddressInDto.OldPassword, user.PasswordHash, user.PasswordSalt))
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "Current password is incorrect.";
                    return baseResponseDto;
                }
                // Update to new password
                CreatePasswordHash(userAddressInDto.NewPassword, out string newHashed, out string newSalted);
                user.PasswordHash = newHashed;
                user.PasswordSalt = newSalted;
                await _userDAO.UpdateUser(user);
                baseResponseDto.Result = ResultValue.Success;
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

        public async Task<BaseResponseDto> UpdateUserProfile(UserProfileUpdateDto userAddressInDto, string userId)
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
                if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid userGuid))
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "Invalid user ID.";
                    return baseResponseDto;
                }
                var user = await _userDAO.GetUserById(userGuid);
                if (user == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = "User not found.";
                    return baseResponseDto;
                }
                // Check if the new email is already in use by another user
                if (!string.Equals(user.Email, userAddressInDto.Email, StringComparison.OrdinalIgnoreCase))
                {
                    var existingUser = await _userDAO.GetUserByEmail(userAddressInDto.Email);
                    if (existingUser != null && existingUser.Id != user.Id)
                    {
                        baseResponseDto.Result = ResultValue.Failed;
                        baseResponseDto.Message = "Email is already in use by another account.";
                        return baseResponseDto;
                    }
                }
                if (!string.IsNullOrEmpty(userAddressInDto.UserName))
                {
                    user.UserName = userAddressInDto.UserName;
                }
                // Update user profile details
                user.Email = userAddressInDto.Email;
                await _userDAO.UpdateUser(user);
                baseResponseDto.Result = ResultValue.Success;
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


        private static void CreatePasswordHash(string password, out string passwordHash, out string passwordSalt)
        {
            byte[] saltBytes = RandomNumberGenerator.GetBytes(16);
            passwordSalt = Convert.ToBase64String(saltBytes);

            using var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                saltBytes,
                Iterations,
                HashAlgorithmName.SHA512
            );
            byte[] hashBytes = pbkdf2.GetBytes(HashSize);
            passwordHash = Convert.ToBase64String(hashBytes);
        }
        public static bool VerifyHashedPassword(string password, string passwordHash, string passwordSalt)
        {
            byte[] saltBytes = Convert.FromBase64String(passwordSalt);
            byte[] hashBytes = Convert.FromBase64String(passwordHash);

            using var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                saltBytes,
                Iterations,
                HashAlgorithmName.SHA512
            );
            byte[] testHash = pbkdf2.GetBytes(HashSize);
            return CryptographicOperations.FixedTimeEquals(testHash, hashBytes);
        }
    }
}
