using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.ProductImageDtos.InDto;
using Shared.Constants;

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
            var result = await _service.GetImageById(id);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoData) return NoContent();
            return BadRequest(result);
        }

        [HttpGet("product/{productId}")]
        public IActionResult GetByProduct(int productId)
        {
            return Ok(_service.GetImagesByProductId(productId));
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] InsertProductImageInDto dto)
        {
            var result = await _service.InsertImage(dto);
            if (result.Result == ResultValue.Success) return Ok();
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateProductImageInDto dto)
        {
            var result = await _service.UpdateImage(dto);
            if (result.Result == ResultValue.Success) return Ok();
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteImage(id);
            if (result.Result == ResultValue.Success) return Ok();
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }
    }
}


