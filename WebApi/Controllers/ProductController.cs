using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Services.Interfaces;
using Shared.Dtos.ProductDtos.InDto;
using Shared.Dtos.ProductDtos.OutDto;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(IProductService productService) : ODataController
    {
        private readonly IProductService _productService = productService;

        [HttpGet]
        [EnableQuery]
        public IActionResult Get([FromQuery] uint? categoryId, [FromQuery] uint[]? collectionId)
        {
            var products = _productService.GetProducts(categoryId,collectionId);
            return Ok(products);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(uint id)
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
        public async Task<IActionResult> Delete(uint id)
        {
            var result = await _productService.DeleteProduct(id);
            if (result.Result == Shared.Constants.ResultValue.Success) return Ok();
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == Shared.Constants.ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }
    }
}
