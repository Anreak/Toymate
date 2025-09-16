using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.ProductImageDtos.InDto;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductImageController : ControllerBase
    {
        private readonly IProductImageService _service;

        public ProductImageController(IProductImageService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAllImages());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var entity = await _service.GetImageById(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpGet("product/{productId}")]
        public IActionResult GetByProduct(int productId)
        {
            return Ok(_service.GetImagesByProductId(productId));
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] InsertProductImageInDto dto)
        {
            await _service.InsertImage(dto);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateProductImageInDto dto)
        {
            await _service.UpdateImage(dto);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteImage(id);
            return NoContent();
        }
    }
}


