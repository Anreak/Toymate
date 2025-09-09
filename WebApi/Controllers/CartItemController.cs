using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.CartItemDtos;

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
        public IActionResult GetAll()
        {
            var cartItems = _cartItemService.GetAllCart();
            return Ok(cartItems);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var cartItem = await _cartItemService.GetCartById(id);
            if (cartItem == null)
            {
                return NotFound();
            }
            return Ok(cartItem);
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] InsertCartInDto cartItemDto)
        {
            await _cartItemService.InsertCart(cartItemDto);
            // A real-world app would return a CreatedAtAction result
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateCartInDto cartItemDto)
        {
            await _cartItemService.UpdateCart(cartItemDto);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _cartItemService.DeleteCart(id);
            return NoContent(); // 204 No Content is a common success response for deletion
        }
    }
}
