using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.UserDtos;
using Shared.Constants;
using DAL.Implementations;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserService userService) : ControllerBase
    {
        private readonly IUserService _userService = userService;
        [HttpGet("addresses/{userId}")]
        public IActionResult GetUserAddresses(Guid userId)
        {
            var addresses = _userService.GetUserAddress(userId);
            return Ok(addresses);
        }
        [HttpPost("addresses")]
        public async Task<IActionResult> AddUserAddress([FromBody] UserAddressDto userAddressDto)
        {
            var result = await _userService.AddUserAddress(userAddressDto);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }
        [HttpPut("addresses")]
        public async Task<IActionResult> UpdateUserAddress([FromBody] UserAddressUpdateDto userAddressDto)
        {
            var result = await _userService.UpdateUserAddress(userAddressDto);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }
        [HttpDelete("addresses/{addressId}")]
        public async Task<IActionResult> DeleteUserAddress(uint addressId)
        {
            var result = await _userService.DeleteUserAddress(addressId);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpPost("staff/Create")]
        public async Task<IActionResult> AddStaff([FromBody] UserAddressDto userAddressDto)
        {
            var result = await _userService.AddUserAddress(userAddressDto);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpPost("Staff/Delete")]
        public async Task<IActionResult> DeleteStaff([FromBody] UserAddressDto userAddressDto)
        {
            var result = await _userService.AddUserAddress(userAddressDto);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpPost("Staff/Update")]
        public async Task<IActionResult> UpdateStaff([FromBody] UserAddressDto userAddressDto)
        {
            var result = await _userService.AddUserAddress(userAddressDto);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }


        //[HttpGet("user")]
        //public async Task<IActionResult> GetAllUser()
        //{
        //    var result = await _userService.AddUserAddress(userAddressDto);
        //    if (result.Result == ResultValue.Success) return Ok(result);
        //    if (result.Result == ResultValue.NoColumnChanged) return NoContent();
        //    return BadRequest(result);
        //}

        //[HttpPost("User_Profile/UpdatePassWord")]
        //public async Task<IActionResult> UpdatePassword()
        //{
        //    var result = await _userService.AddUserAddress(userAddressDto);
        //    if (result.Result == ResultValue.Success) return Ok(result);
        //    if (result.Result == ResultValue.NoColumnChanged) return NoContent();
        //    return BadRequest(result);
        //}

        //[HttpPost("User_Profile/UpdateProfile")]
        //public async Task<IActionResult> UpdateUserProfile()
        //{
        //    var result = await _userService.AddUserAddress(userAddressDto);
        //    if (result.Result == ResultValue.Success) return Ok(result);
        //    if (result.Result == ResultValue.NoColumnChanged) return NoContent();
        //    return BadRequest(result);
        //}
    }
}
