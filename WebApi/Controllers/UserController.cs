using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.UserDtos;
using Shared.Constants;
using DAL.Implementations;
using Microsoft.AspNetCore.Authorization;
using Shared.Dtos.AuthenticationDtos.InDto;
using System.Security.Claims;
using Microsoft.AspNetCore.OData.Query;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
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
        [Authorize(Policy = "Admin")]   
        public async Task<IActionResult> AddStaff([FromBody] RegisterDto dto)
        {
            var result = await _userService.AddStaff(dto);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpPost("Staff/Delete/{id}")]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> DeleteStaff(Guid id)
        {
            var result = await _userService.DeleteStaff(id);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpPost("Staff/Update")]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> UpdateStaff([FromBody] RegisterDto dto)
        {
            var result = await _userService.UpdateStaff(dto);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpGet("User/BlackList/{id}")]
        [Authorize(Policy = "AdminOrStaff")]
        public async Task<IActionResult> BlackListUser(Guid id)
        {
            var result = await _userService.BlackListUser(id);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }


        [HttpGet("user")]
        [EnableQuery(PageSize = 20)]
        [Authorize(Policy = "AdminOrStaff")]    
        public IActionResult GetAllUser()
        {
            var result = _userService.GetAllUser();
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpGet("User_Profile")]
        public IActionResult GetUserProfile(Guid userId)
        {
            var result =  _userService.GetUserProfile(userId);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpPost("User_Profile/UpdatePassWord")]
        [Authorize]
        public async Task<IActionResult> UpdatePassword(UserPasswordChangeDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _userService.UpdatePassword(dto,userId);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpPost("User_Profile/UpdateProfile")]
        [Authorize]
        public async Task<IActionResult> UpdateUserProfile(UserProfileUpdateDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _userService.UpdateUserProfile(dto,userId);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }
    }
}
