using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.ReviewDtos.InDto;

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
            return Ok(_service.GetAllReviews());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var entity = await _service.GetReviewById(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpGet("product/{productId}")]
        public IActionResult GetByProduct(int productId)
        {
            return Ok(_service.GetReviewsByProductId(productId));
        }

        [HttpGet("user/{userId}")]
        public IActionResult GetByUser(int userId)
        {
            return Ok(_service.GetReviewsByUserId(userId));
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] InsertReviewInDto dto)
        {
            await _service.InsertReview(dto);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateReviewInDto dto)
        {
            await _service.UpdateReview(dto);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteReview(id);
            return NoContent();
        }
    }
}


