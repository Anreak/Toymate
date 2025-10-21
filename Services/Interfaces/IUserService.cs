using Shared.Dtos;
using Shared.Dtos.AuthenticationDtos.InDto;
using Shared.Dtos.UserDtos;

namespace Services.Interfaces
{
    public interface IUserService
    {
        public List<UserAddressOutDto> GetUserAddress(Guid userId);
        public Task<BaseResponseDto> AddUserAddress(UserAddressDto userAddressInDto);
        public Task<BaseResponseDto> AddStaff(RegisterDto registerDto);
        public Task<BaseResponseDto> DeleteStaff(Guid userId);
        public Task<BaseResponseDto> UpdateStaff(RegisterDto registerDto);
        public BaseResponseDto GetAllUser();
        public Task<BaseResponseDto> BlackListUser(Guid userId);
        public BaseResponseDto GetUserProfile(Guid userId);
        public Task<BaseResponseDto> UpdatePassword(UserPasswordChangeDto userAddressInDto, string userId);
        public Task<BaseResponseDto> UpdateUserProfile(UserProfileUpdateDto userAddressInDto, string userId);
        public Task<BaseResponseDto> UpdateUserAddress(UserAddressUpdateDto userAddressInDto);
        public Task<BaseResponseDto> DeleteUserAddress(uint userAddressId);
    }
}
