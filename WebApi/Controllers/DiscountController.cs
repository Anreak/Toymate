using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.DiscountDtos.InDto;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountController : ControllerBase
    {
        private readonly IDiscountService _discountService;

        public DiscountController(IDiscountService discountService)
        {
            _discountService = discountService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var discounts = _discountService.GetAllDiscounts();
            return Ok(discounts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var discount = await _discountService.GetDiscountById(id);
            if (discount == null)
            {
                return NotFound();
            }
            return Ok(discount);
        }

        [HttpGet("code/{code}")]
        public async Task<IActionResult> GetByCode(string code)
        {
            var discount = await _discountService.GetDiscountByCode(code);
            if (discount == null)
            {
                return NotFound();
            }
            return Ok(discount);
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] InsertDiscountInDto discountDto)
        {
            await _discountService.InsertDiscount(discountDto);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateDiscountInDto discountDto)
        {
            await _discountService.UpdateDiscount(discountDto);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _discountService.DeleteDiscount(id);
            return NoContent();
        }
    }
}


