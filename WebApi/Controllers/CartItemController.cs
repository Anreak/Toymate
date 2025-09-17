using DAL.Implementations;
using DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.CartItemInDtos.InDto;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartItemController : ControllerBase
    {
        private readonly ICartItemService _cartItemService;

        // Use constructor injection to get the service instance
        public CartItemController(ICartItemService cartItemService)
        {
            _cartItemService = cartItemService;
        }

        [HttpGet]
        
        public IQueryable<Cartitem> GetAll()
        {
            return  _cartItemService.GetAllCart();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _cartItemService.GetCartById(id);
            if (result.Result == Shared.Constants.ResultValue.Success)
            {
                return Ok(result);
            }else if (result.Result == Shared.Constants.ResultValue.NoData)
            {
                return NoContent(); 
            }
            else
            {
                return BadRequest(result);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] InsertCartInDto cartItemDto)
        {
            var result = await _cartItemService.InsertCart(cartItemDto);
            if (result.Result == Shared.Constants.ResultValue.Success)
            {
                return Ok();
            }
            else if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
            {
                return NoContent();
            }
            else
            {
                return BadRequest(result);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateCartInDto cartItemDto)
        {
            var result = await _cartItemService.UpdateCart(cartItemDto);
            if (result.Result == Shared.Constants.ResultValue.Success)
            {
                return Ok();
            }
            else if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
            {
                return NoContent();
            }
            else if (result.Result == Shared.Constants.ResultValue.ModificationError)
            {
                return Conflict(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _cartItemService.DeleteCart(id);
            if (result.Result == Shared.Constants.ResultValue.Success)
            {
                return Ok();
            }
            else if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
            {
                return NoContent();
            }
            else if (result.Result == Shared.Constants.ResultValue.ModificationError)
            {
                return Conflict(result);
            }
            else
            {
                return BadRequest(result);
            }
        }
    }
}
