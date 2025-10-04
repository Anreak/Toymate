using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressController(IAddressService addressService) : ControllerBase
    {
        private readonly IAddressService _addressService = addressService;
        [HttpGet("provinces")]
        public async Task<IActionResult> GetProvinces()
        {
            var provinces = await _addressService.GetProvinces();
            return Ok(provinces);
        }
        [HttpGet("districts/{provinceId}")]
        public async Task<IActionResult> GetDistricts(uint provinceId)
        {
            var districts = await _addressService.GetDistricts(provinceId);
            return Ok(districts);
        }
        [HttpGet("wards/{districtId}")]
        public async Task<IActionResult> GetWards(uint districtId)
        {
            var wards = await _addressService.GetWards(districtId);
            return Ok(wards);
        }

    }
}
