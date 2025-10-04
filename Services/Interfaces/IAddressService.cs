using Shared.Dtos.AddressDtos;

namespace Services.Interfaces
{
    public interface IAddressService
    {
        public Task<List<AddressOutDto>> GetProvinces();
        public Task<List<AddressOutDto>> GetDistricts(uint provinceId);
        public Task<List<AddressOutDto>> GetWards(uint districtId);
    }
}
