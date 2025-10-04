using Shared.Dtos;
using Shared.Dtos.UserDtos;

namespace Services.Interfaces
{
    public interface IUserService
    {
        public List<UserAddressOutDto> GetUserAddress(Guid userId);
        public Task<BaseResponseDto> AddUserAddress(UserAddressDto userAddressInDto);
        public Task<BaseResponseDto> UpdateUserAddress(UserAddressUpdateDto userAddressInDto);
        public Task<BaseResponseDto> DeleteUserAddress(uint userAddressId);
    }
}
