using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Services.Interfaces;
using DAL.Models;
using Shared.Dtos.BlacklistedentryDtos;
using Shared.Dtos.AddressDtos;
using Shared.Dtos.ChatmessageDtos;
using Microsoft.AspNetCore.Authorization;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "AdminOrStaff")]
    public class BlacklistedentryController(IBlacklistedentryService service) : ODataController
    {
        private readonly IBlacklistedentryService _service = service;

        [HttpGet]
        [ProducesResponseType(typeof(
        IQueryable<Blacklistedentry>), StatusCodes.Status200OK)]
        [EnableQuery]
        public IActionResult Get()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ChatconversatiOutDto), StatusCodes.Status200OK)]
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
        public async Task<IActionResult> Insert([FromBody] BlacklistedentryInsertDto entity)
        {
            var result = await _service.Insert(entity);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok();
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            return BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] BlacklistedentryUpdateDto entity)
        {
            var result = await _service.Update(entity);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok();
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            if (result.Result == Shared.Constants.ResultValue.ModificationError)
                return Conflict(result);
            return BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(uint id)
        {
            var result = await _service.Delete(id);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok();
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            if (result.Result == Shared.Constants.ResultValue.ModificationError)
                return Conflict(result);
            return BadRequest(result);
        }
    }
}
