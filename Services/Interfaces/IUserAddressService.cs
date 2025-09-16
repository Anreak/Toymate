using DAL.Models;
using Shared.Dtos.UserAddressDtos.InDto;

namespace Services.Interfaces
{
    public interface IUserAddressService
    {
        IQueryable<Useraddress> GetAllAddresses();
        Task<Useraddress?> GetById(int id);
        IQueryable<Useraddress> GetByUserId(int userId);
        Task Insert(InsertUserAddressInDto address);
        Task Update(UpdateUserAddressInDto address);
        Task Delete(int id);
    }
}


