using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.UserAddressDtos.InDto;

namespace Services.Interfaces
{
    public interface IUserAddressService
    {
        IQueryable<Useraddress> GetAllAddresses();
        Task<BaseResponseDto> GetById(int id);
        IQueryable<Useraddress> GetByUserId(Guid userId);
        Task<BaseResponseDto> Insert(InsertUserAddressInDto address);
        Task<BaseResponseDto> Update(UpdateUserAddressInDto address);
        Task<BaseResponseDto> Delete(int id);
    }
}


