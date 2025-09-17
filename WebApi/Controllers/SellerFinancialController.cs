using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.SellerFinancialDtos.InDto;
using Shared.Constants;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SellerFinancialController : ControllerBase
    {
        private readonly ISellerFinancialService _service;

        public SellerFinancialController(ISellerFinancialService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAllSellerFinancials());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _service.GetById(id);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoData) return NoContent();
            return BadRequest(result);
        }

        [HttpGet("seller/{sellerId}")]
        public async Task<IActionResult> GetBySeller(int sellerId)
        {
            var result = await _service.GetBySellerId(sellerId);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoData) return NoContent();
            return BadRequest(result);
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] InsertSellerFinancialInDto dto)
        {
            var result = await _service.Insert(dto);
            if (result.Result == ResultValue.Success) return Ok();
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateSellerFinancialInDto dto)
        {
            var result = await _service.Update(dto);
            if (result.Result == ResultValue.Success) return Ok();
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.Delete(id);
            if (result.Result == ResultValue.Success) return Ok();
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }
    }
}


