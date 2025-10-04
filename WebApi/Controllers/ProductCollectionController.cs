using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.ProductCollectionDtos.InDto;
using Shared.Constants;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductCollectionController : ControllerBase
    {
        private readonly IProductCollectionService _service;

        public ProductCollectionController(IProductCollectionService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAllCollections());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(uint id)
        {
            var result = await _service.GetCollectionById(id);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoData) return NoContent();
            return BadRequest(result);
        }

        [HttpGet("seller/{sellerId}")]
        public IActionResult GetBySeller(int sellerId)
        {
            return Ok(_service.GetCollectionsBySellerId(sellerId));
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] InsertProductCollectionInDto dto)
        {
            var result = await _service.InsertCollection(dto);
            if (result.Result == ResultValue.Success) return Ok();
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateProductCollectionInDto dto)
        {
            var result = await _service.UpdateCollection(dto);
            if (result.Result == ResultValue.Success) return Ok();
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(uint id)
        {
            var result = await _service.DeleteCollection(id);
            if (result.Result == ResultValue.Success) return Ok();
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }
    }
}


