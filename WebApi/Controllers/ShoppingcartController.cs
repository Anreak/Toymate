using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Services.Interfaces;
using Shared.Dtos.ShoppingcartDtos;
using System.Security.Claims;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ShoppingcartController(IShoppingcartService service) : ODataController
    {
        private readonly IShoppingcartService _service = service;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userId, out Guid resId))
            {
                return Unauthorized();
            }
            var result = await _service.GetByUserId(resId);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            return BadRequest(result);
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] ShoppingcartInsertDto entity)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userId, out Guid resId))
            {
                return Unauthorized();
            }
            var result = await _service.Insert(entity, resId);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            return BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ShoppingcartUpdateDto entity)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userId, out Guid resId))
            {
                return Unauthorized();
            }
            var result = await _service.Update(entity, resId);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            if (result.Result == Shared.Constants.ResultValue.ModificationError)
                return Conflict(result);
            return BadRequest(result);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userId, out Guid resId))
            {
                return Unauthorized();
            }
            var result = await _service.Delete(resId);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            if (result.Result == Shared.Constants.ResultValue.ModificationError)
                return Conflict(result);
            return BadRequest(result);
        }
    }
}
