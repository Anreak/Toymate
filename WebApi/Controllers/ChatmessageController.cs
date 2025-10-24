using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Services.Interfaces;
using DAL.Models;
using Shared.Dtos.ChatmessageDtos;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Shared.Dtos.CategoryDtos.OutDto;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ChatmessageController(IChatmessageService service) : ODataController
    {
        private readonly IChatmessageService _service = service;

        [HttpGet]
        [ProducesResponseType(typeof(CategoryOutDto), StatusCodes.Status200OK)]
        public IActionResult GetMessage()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result =  _service.GetByUserId(userId);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            return BadRequest(result);
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] ChatmessageInsertDto entity)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _service.SendMessage(entity, userId);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            return BadRequest(result);
        }


        [HttpGet("/messageTo/{receiverId}")]
        public async Task<IActionResult> Insert(Guid receiverId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _service.GetChatMessages(receiverId, userId);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            return BadRequest(result);
        }

        //[HttpPut]
        //public async Task<IActionResult> Update([FromBody] ChatmessageUpdateDto entity)
        //{
        //    var result = await _service.Update(entity);
        //    if (result.Result == Shared.Constants.ResultValue.Success)
        //        return Ok();
        //    if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
        //        return NoContent();
        //    if (result.Result == Shared.Constants.ResultValue.ModificationError)
        //        return Conflict(result);
        //    return BadRequest(result);
        //}

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(uint id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _service.Delete(id, userId);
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
