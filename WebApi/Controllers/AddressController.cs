using DAL.Implementations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.AddressDtos;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AddressController(IAddressService addressService) : ControllerBase
    {
        private readonly IAddressService _addressService = addressService;
        [HttpGet("provinces")]
        [ProducesResponseType(typeof(List<AddressOutDto>), StatusCodes.Status200OK)] 
        public async Task<IActionResult> GetProvinces()
        {
            var provinces = await _addressService.GetProvinces();
            return Ok(provinces);
        }
        [HttpGet("districts/{provinceId}")]
        [ProducesResponseType(typeof(List<AddressOutDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDistricts(uint provinceId)
        {
            var districts = await _addressService.GetDistricts(provinceId);
            return Ok(districts);
        }
        [HttpGet("wards/{districtId}")]
        [ProducesResponseType(typeof(List<AddressOutDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetWards(uint districtId)
        {
            var wards = await _addressService.GetWards(districtId);
            return Ok(wards);
        }

    }
}

