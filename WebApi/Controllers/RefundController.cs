using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos.RefundDtos;
using Shared.Dtos.RefundDtos.OutDto;
using Shared.Constants;
using System.Security.Claims;
using System.Linq;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RefundController : ControllerBase
    {
        private readonly IRefundService _service;

        public RefundController(IRefundService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Policy = "AdminOrStaff")]
        public IActionResult Get()
        {
            var data = _service.GetAll()
                .Select(r => new RefundViewOutDto
                {
                    Id = r.Id,
                    OrderId = r.OrderId,
                    UserId = r.UserId,
                    Amount = r.Amount,
                    Reason = r.Reason,
                    Status = r.Status,
                    RequestDate = r.RequestDate,
                    CompletionDate = r.CompletionDate,
                    RefundTransactionId = r.RefundTransactionId
                });
            return Ok(data);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "AdminOrStaff")]
        public async Task<IActionResult> Get(uint id)
        {
            var result = await _service.GetById(id); 
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoData) return NoContent();
            return BadRequest(result);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Insert([FromBody] RefundInsertDto dto)
        {
            dto.UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _service.Insert(dto); 
            if (result.Result == ResultValue.Success) return Ok(result.Data);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            return BadRequest(result);
        }

        [HttpPut]
        [Authorize(Policy = "AdminOrStaff")]
        public async Task<IActionResult> Update([FromBody] RefundUpdateDto dto)
        {
            var result = await _service.Update(dto);
            if (result.Result == ResultValue.Success) return Ok(result.Data);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOrStaff")]
        public async Task<IActionResult> Delete(uint id)
        {
            var result = await _service.Delete(id);
            if (result.Result == ResultValue.Success) return Ok(result);
            if (result.Result == ResultValue.NoColumnChanged) return NoContent();
            if (result.Result == ResultValue.ModificationError) return Conflict(result);
            return BadRequest(result);
        }
    }
}
