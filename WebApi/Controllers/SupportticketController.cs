using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Services.Interfaces;
using DAL.Models;
using Shared.Dtos.SupportticketDtos;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupportticketController(ISupportticketService service) : ODataController
    {
        private readonly ISupportticketService _service = service;

        [HttpGet]
        [EnableQuery]
        [Authorize(Policy = "AdminOrStaff")]
        public IActionResult Get(bool getProcessing = false, bool getCompleted = false)
        {
            return Ok(_service.GetAll(getProcessing, getCompleted));
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "AdminOrStaff")]
        public async Task<IActionResult> Get(uint id)
        {
            var result = await _service.GetById(id);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            return BadRequest(result);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Insert([FromBody] SupportTicketInDto entity)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _service.Insert(entity, userId);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            return BadRequest(result);
        }

        [HttpGet("Process/{id}")]
        [Authorize(Policy = "AdminOrStaff")]
        public async Task<IActionResult> ProcessTicket(uint id)
        {
            var result = await _service.ProcessTicket(id);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            if (result.Result == Shared.Constants.ResultValue.ModificationError)
                return Conflict(result);
            return BadRequest(result);
        }

        [HttpGet("Complete/{id}")]
        [Authorize(Policy = "AdminOrStaff")]
        public async Task<IActionResult> CompleteTicket(uint id)
        {
            var result = await _service.CompleteTicket(id);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            if (result.Result == Shared.Constants.ResultValue.ModificationError)
                return Conflict(result);
            return BadRequest(result);
        }
    }
}
