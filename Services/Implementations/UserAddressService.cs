using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Services.Utils;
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

        public async Task<Useraddress?> GetById(int id)
        {
            return await _addressDAO.GetById(id);
        }

        public IQueryable<Useraddress> GetByUserId(int userId)
        {
            return _addressDAO.GetByUserId(userId);
        }

        public async Task Insert(InsertUserAddressInDto dto)
        {
            var entity = AutoMapperConfig.Mapper.Map<Useraddress>(dto);
            await _addressDAO.Insert(entity);
        }

        public async Task Update(UpdateUserAddressInDto dto)
        {
            var entity = AutoMapperConfig.Mapper.Map<Useraddress>(dto);
            await _addressDAO.Update(entity);
        }

        public async Task Delete(int id)
        {
            var entity = await _addressDAO.GetById(id);
            if (entity != null)
            {
                await _addressDAO.Delete(entity);
            }
        }
    }
}


