using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.DiscountDtos.InDto;
using Shared.Constants;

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
        public async Task<IActionResult> Get(uint id)
        {
            var result = await _discountService.GetDiscountById(id);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoData) return NoContent();
            return BadRequest(result);
        }

        [HttpGet("code/{code}")]
        public async Task<IActionResult> GetByCode(string code)
        {
            var result = await _discountService.GetDiscountByCode(code);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoData) return NoContent();
            return BadRequest(result);
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] InsertDiscountInDto discountDto)
        {
            var result = await _discountService.InsertDiscount(discountDto);
            if (result.Result == ResultValue.Success) return Ok();
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateDiscountInDto discountDto)
        {
            var result = await _discountService.UpdateDiscount(discountDto);
            if (result.Result == ResultValue.Success) return Ok();
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(uint id)
        {
            var result = await _discountService.DeleteDiscount(id);
            if (result.Result == ResultValue.Success) return Ok();
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }
    }
}


