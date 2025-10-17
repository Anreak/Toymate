using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Services.Interfaces;
using DAL.Models;
using Shared.Dtos.OrderDtos;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Shared.Dtos;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController(IOrderService service) : ODataController
    {
        private readonly IOrderService _service = service;

        [HttpGet]
        [EnableQuery]
        [Authorize(Policy = "AdminOrStaff")]
        public IActionResult Get()
        {
            return Ok(_service.GetAll());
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

        [HttpGet("seller")]
        [Authorize(Policy = "SellerOrAdminOrStaff")]
        public async Task<IActionResult> GetOrders()
        {
            var sellerId = User?.Identity?.Name;
            var result = await _service.GetOrders(sellerId);
            if(result == null)
                return BadRequest(result);
            if(result.Result == Shared.Constants.ResultValue.Unauthorized)
                return Unauthorized(result);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            return BadRequest(result);
        }


        [HttpGet("user-sellers")]
        [Authorize]
        public async Task<IActionResult> GetUserOrderSellers()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userId, out Guid resId))
            {
                return Unauthorized();
            }
            var result = await _service.GetUserSellerOrders(resId);
            if (result == null)
                return BadRequest(result);
            if (result.Result == Shared.Constants.ResultValue.Unauthorized)
                return Unauthorized(result);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            return BadRequest(result);
        }


        [HttpPost("GetCost")]
        [Authorize]
        public async Task<IActionResult> GetCost([FromBody] OrderInsertDto entity)
        {
            var result = await _service.GetCost(entity);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            return BadRequest(result);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Insert([FromBody] OrderInsertDto entity)
        {
            var result = await _service.Insert(entity);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            return BadRequest(result);
        }

        [HttpPut]
        [Authorize(Policy = "SellerOrAdminOrStaff")]
        public async Task<IActionResult> Update([FromBody] OrderUpdateDto entity)
        {
            var result = await _service.Update(entity);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            if (result.Result == Shared.Constants.ResultValue.ModificationError)
                return Conflict(result);
            return BadRequest(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "SellerOrAdminOrStaff")]
        public async Task<IActionResult> Delete(uint id)
        {
            var result = await _service.Delete(id);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            if (result.Result == Shared.Constants.ResultValue.ModificationError)
                return Conflict(result);
            return BadRequest(result);
        }


        [HttpGet("/GetOrders")]
        [Authorize(Policy = "Seller")]
        public IActionResult GetSellerSellerOrders()
        {
            var sellerId = User.FindFirstValue(ClaimTypes.Name);

            var result = _service.GetSellerSellerOrders(sellerId);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            return BadRequest(result);
        }

        [HttpGet("/ConfirmOrder/{SellerOrderId}")]
        [Authorize(Policy = "Seller")]
        public async Task<IActionResult> ConfirmRequest([FromRoute] uint SellerOrderId)
        {
            var sellerId = User.FindFirstValue(ClaimTypes.Name);

            var result = await _service.ConfirmRequest(sellerId, SellerOrderId);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            return BadRequest(result);
        }

        [HttpGet("/DenyOrder/{SellerOrderId}")]
        [Authorize(Policy = "Seller")]
        public async Task<IActionResult> DenyOrder([FromRoute] uint SellerOrderId)
        {
            var sellerId = User.FindFirstValue(ClaimTypes.Name);

            var result = await _service.DenyOrder(sellerId, SellerOrderId);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            return BadRequest(result);
        }

        [HttpGet("/CancelOrder/{SellerOrderId}")]
        [Authorize]
        public async Task<IActionResult> CancelOrder([FromRoute] uint SellerOrderId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _service.CancelOrder(userId, SellerOrderId);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            return BadRequest(result);
        }
    }
}
