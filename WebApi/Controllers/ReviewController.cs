using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.ReviewDtos.InDto;
using Shared.Constants;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ODataController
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
            return Ok(_service.GetReviewsByProductId(productId));
        }

        [HttpGet("user/{userId}")]
        public IActionResult GetByUser(Guid userId)
        {
            return Ok(_service.GetReviewsByUserId(userId));
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] InsertReviewInDto dto)
        {
            var result = await _service.InsertReview(dto);
            if (result.Result == ResultValue.Success) return Ok();
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateReviewInDto dto)
        {
            var result = await _service.UpdateReview(dto);
            if (result.Result == ResultValue.Success) return Ok();
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }

        [HttpDelete("{id}")]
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


