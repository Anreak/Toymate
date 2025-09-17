using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.ProductDtos.InDto;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        // Use constructor injection to get the service instance
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var products = _productService.GetAllProducts();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _productService.GetProductById(id);
            if (result.Result == Shared.Constants.ResultValue.Success) return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData) return NoContent();
            return BadRequest(result);
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] InsertProductInDto productDto)
        {
            var result = await _productService.InsertProduct(productDto);
            if (result.Result == Shared.Constants.ResultValue.Success) return Ok();
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateProductInDto productDto)
        {
            var result = await _productService.UpdateProduct(productDto);
            if (result.Result == Shared.Constants.ResultValue.Success) return Ok();
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == Shared.Constants.ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productService.DeleteProduct(id);
            if (result.Result == Shared.Constants.ResultValue.Success) return Ok();
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == Shared.Constants.ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }
    }
}
