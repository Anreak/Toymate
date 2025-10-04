using DAL.Implementations;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Shared.Dtos.AddressDtos;

namespace Services.Implementations
{
    public class AddressService(
        ProvinceDAO provinceDAO,
        DistrictDAO districtDAO,
        WardDAO wardDAO) : IAddressService
    {
        private readonly ProvinceDAO _provinceDAO = provinceDAO;
        private readonly DistrictDAO _districtDAO = districtDAO;
        private readonly WardDAO _wardDAO = wardDAO;

        public async Task<List<AddressOutDto>> GetProvinces()
        {
            var provinces = _provinceDAO.GetAll().AsNoTracking();
            return await provinces
                .Select(p => new AddressOutDto
                {
                    Id = p.Id,
                    Name = p.Name
                })
                .ToListAsync();
        }

        public async Task<List<AddressOutDto>> GetDistricts(uint provinceId)
        {
            var districts = await _districtDAO.GetDistrictsByProvinceIdAsync(provinceId) ?? [];
            return districts
                .Select(d => new AddressOutDto
                {
                    Id = d.Id,
                    Name = d.Name
                })
                .ToList();
        }

        public async Task<List<AddressOutDto>> GetWards(uint districtId)
        {
            var wards = await _wardDAO.GetWardsByDistrictIdAsync(districtId) ?? [];
            return wards
                .Select(w => new AddressOutDto
                {
                    Id = w.Id,
                    Name = w.Name
                })
                .ToList();
        }
    }
}