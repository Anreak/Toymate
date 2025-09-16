using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.SellerFinancialDtos.InDto;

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
            var entity = await _service.GetById(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpGet("seller/{sellerId}")]
        public async Task<IActionResult> GetBySeller(int sellerId)
        {
            var entity = await _service.GetBySellerId(sellerId);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] InsertSellerFinancialInDto dto)
        {
            await _service.Insert(dto);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateSellerFinancialInDto dto)
        {
            await _service.Update(dto);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.Delete(id);
            return NoContent();
        }
    }
}


