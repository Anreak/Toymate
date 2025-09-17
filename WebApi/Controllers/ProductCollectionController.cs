using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.ProductCollectionDtos.InDto;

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
        public async Task<IActionResult> Get(int id)
        {
            var entity = await _service.GetCollectionById(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpGet("seller/{sellerId}")]
        public IActionResult GetBySeller(int sellerId)
        {
            return Ok(_service.GetCollectionsBySellerId(sellerId));
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] InsertProductCollectionInDto dto)
        {
            await _service.InsertCollection(dto);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateProductCollectionInDto dto)
        {
            await _service.UpdateCollection(dto);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteCollection(id);
            return NoContent();
        }
    }
}


