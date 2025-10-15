using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.ReviewDtos.InDto;
using Shared.Dtos.ReviewDtos.OutDto;
using Shared.Constants;
using System.Security.Claims;
using System.Linq;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _service;

        public ReviewController(IReviewService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var data = _service.GetAllReviews()
                .Select(r => new ReviewViewOutDto
                {
                    Id = r.Id,
                    ProductId = r.ProductId,
                    UserId = r.UserId,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                });
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(uint id)
        {
            var result = await _service.GetReviewById(id); 
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoData) return NoContent();
            return BadRequest(result);
        }

        [HttpGet("product/{productId}")]
        public IActionResult GetByProduct(uint productId)
        {
            var data = _service.GetReviewsByProductId(productId)
                .Select(r => new ReviewViewOutDto
                {
                    Id = r.Id,
                    ProductId = r.ProductId,
                    UserId = r.UserId,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                });
            return Ok(data);
        }

        [HttpGet("user/{userId:guid}")]
        [Authorize]
        public IActionResult GetByUser(Guid userId)
        {
            var data = _service.GetReviewsByUserId(userId)
                .Select(r => new ReviewViewOutDto
                {
                    Id = r.Id,
                    ProductId = r.ProductId,
                    UserId = r.UserId,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                });
            return Ok(data);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Insert([FromBody] InsertReviewInDto dto)
        {
            dto.UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _service.InsertReview(dto); 
            if (result.Result == ResultValue.Success) return Ok(result.Data);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpPut]
        [Authorize]
        public async Task<IActionResult> Update([FromBody] UpdateReviewInDto dto)
        {
            dto.UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _service.UpdateReview(dto); 
            if (result.Result == ResultValue.Success) return Ok(result.Data);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(uint id)
        {
            var result = await _service.DeleteReview(id);
            if (result.Result == ResultValue.Success) return Ok();
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }
    }
}
