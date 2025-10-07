using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Services.Interfaces;
using Shared.Dtos.ShoppingcartDtos;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShoppingcartController(IShoppingcartService service) : ODataController
    {
        private readonly IShoppingcartService _service = service;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            if (!Guid.TryParse(User?.Identity?.Name, out Guid sellerId))
            {
                return Unauthorized();
            }
            var result = await _service.GetByUserId(sellerId);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            return BadRequest(result);
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] ShoppingcartInsertDto entity)
        {
            if (!Guid.TryParse(User?.Identity?.Name, out Guid sellerId))
            {
                return Unauthorized();
            }
            var result = await _service.Insert(entity, sellerId);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok();
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            return BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ShoppingcartUpdateDto entity)
        {
            if (!Guid.TryParse(User?.Identity?.Name, out Guid sellerId))
            {
                return Unauthorized();
            }
            var result = await _service.Update(entity, sellerId);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok();
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            if (result.Result == Shared.Constants.ResultValue.ModificationError)
                return Conflict(result);
            return BadRequest(result);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete()
        {
            if (!Guid.TryParse(User?.Identity?.Name, out Guid sellerId))
            {
                return Unauthorized();
            }
            var result = await _service.Delete(sellerId);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok();
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            if (result.Result == Shared.Constants.ResultValue.ModificationError)
                return Conflict(result);
            return BadRequest(result);
        }
    }
}
