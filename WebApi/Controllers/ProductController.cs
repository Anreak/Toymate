using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Services.Interfaces;
using Shared.Dtos.ProductDtos.InDto;
using Shared.Dtos.ProductDtos.OutDto;
using System.Security.Claims;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(IProductService productService, IImageService imageService) : ODataController
    {
        private readonly IProductService _productService = productService;
        private readonly IImageService _imageService = imageService;

        [HttpGet]
        [EnableQuery]
        public IActionResult Get([FromQuery] uint? categoryId, [FromQuery] uint[]? collectionId)
        {
            var role = User.FindAll(ClaimTypes.Role);
            List<string> roleNames = role
                .Select(c => c.Value) 
                .ToList();
                return Ok(_productService.GetProducts(categoryId, collectionId, roleNames));
        }


        [HttpGet("Shop")]
        [EnableQuery]
        public IActionResult GetBySeller([FromQuery] uint? categoryId, [FromQuery] uint[]? collectionId, [FromQuery] uint? SellerId)
        {
            var role = User.FindAll(ClaimTypes.Role);
            List<string> roleNames = role
                .Select(c => c.Value)
                .ToList();
            return Ok(_productService.GetProducts(categoryId, collectionId, roleNames, SellerId));
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(uint id)
        {
            var role = User.FindAll(ClaimTypes.Role);
            List<string> roleNames = role
                .Select(c => c.Value)
                .ToList();
            var result = await _productService.GetProductById(id, roleNames);
            if (result.Result == Shared.Constants.ResultValue.Success) return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData) return NoContent();
            return BadRequest(result);
        }

        [HttpPost]
        [Authorize(Policy = "SellerOrAdminOrStaff")]
        public async Task<IActionResult> Insert([FromBody] InsertProductInDto productDto)
        {
            var id = User.FindFirstValue(ClaimTypes.Name);

            var result = await _productService.InsertProduct(productDto,id);
            if (result.Result == Shared.Constants.ResultValue.Success) return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpPut]
        [Authorize(Policy = "SellerOrAdminOrStaff")]
        public async Task<IActionResult> Update([FromBody] UpdateProductInDto productDto)
        {
            var id = User.FindFirstValue(ClaimTypes.Name);
            var role = User.FindAll(ClaimTypes.Role);
            List<string> roleNames = role
                .Select(c => c.Value)
                .ToList();
            var result = await _productService.UpdateProduct(productDto,id, roleNames);
            if (result.Result == Shared.Constants.ResultValue.Success) return Ok();
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == Shared.Constants.ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "SellerOrAdminOrStaff")]
        public async Task<IActionResult> Delete(uint id)
        {

            var role = User.FindAll(ClaimTypes.Role);
            List<string> roleNames = role
                .Select(c => c.Value)
                .ToList();
            var uid = User.FindFirstValue(ClaimTypes.Name);
            var result = await _productService.DeleteProduct(id,uid, roleNames);
            if (result.Result == Shared.Constants.ResultValue.Success) return Ok();
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == Shared.Constants.ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }

        [HttpPost("upload/{productId}")]
        [Authorize(Policy = "SellerOrAdminOrStaff")]
        public async Task<IActionResult> UploadProductImage(uint productId, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            using (var fileStream = file.OpenReadStream())
            {
                if (fileStream.Length > 2 * 1024 * 1024)
                {
                    return BadRequest("File size exceeds the 5MB limit.");
                }
                var fileName = file.FileName;
                var contentType = file.ContentType;

                var result = await _imageService.SaveImageAsync(
                    productId,
                    fileStream,
                    fileName,
                    contentType
                );

                if (result == null)
                    return BadRequest(result);
                if (result.Result == Shared.Constants.ResultValue.Unauthorized)
                    return Unauthorized(result);
                if (result.Result == Shared.Constants.ResultValue.Success)
                    return Ok(result);
                if (result.Result == Shared.Constants.ResultValue.NoData)
                    return NoContent();
                else
                    return BadRequest(result);

            }
        }

        [HttpDelete("upload/{id}")]
        [Authorize(Policy = "SellerOrAdminOrStaff")]
        public async Task<IActionResult> DeleteProductImage(uint id)
        {
            var result = await _imageService.DeleteImagesByImageId(id);
            if (result == null)
                return BadRequest(result);
            if (result.Result == Shared.Constants.ResultValue.Unauthorized)
                return Unauthorized(result);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            else
                return BadRequest(result);
        }
    }
}
