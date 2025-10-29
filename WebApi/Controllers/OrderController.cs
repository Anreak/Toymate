using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Services.Interfaces;
using Shared.Dtos.OrderDtos;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Shared.Constants;
using System.Threading.Tasks; // <== THÊM using này

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ODataController
    {
        private readonly IOrderService _service;
        private readonly IConfiguration _config;

        public OrderController(IOrderService service,IConfiguration config)
        {
            _service = service;
            _config = config;
        }

        [HttpGet("Test")]
        public IActionResult GetTest()
        {
            return Ok($"{_config["GHTKSecret:ApiToken"]} and {_config["GHTKSecret:PartnerCode"]}");
        }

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
            var user = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _service.Insert(entity, user);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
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

        [HttpGet("/GetOrdersById/{sellerOrdersId}")]
        [Authorize]
        public async Task<IActionResult> GetSellerSellerOrdersById(uint sellerOrdersId)
        {
            var sellerId = User.FindFirstValue(ClaimTypes.Name);
            var role = User.FindAll(ClaimTypes.Role);
            List<string> roleNames = role
                .Select(c => c.Value)
                .ToList();
            var result = await _service.GetSellerSellerOrdersById(sellerId, sellerOrdersId, roleNames);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            if(result.Result == ResultValue.Unauthorized)
                return Unauthorized();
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

        [HttpGet("/UserChangeOrder/{SellerOrderId}/{OrderState}")]
        [Authorize]
        public async Task<IActionResult> CancelOrder([FromRoute] uint SellerOrderId, string OrderState)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _service.CustmerChangeOrder(userId, SellerOrderId, OrderState);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return NoContent();
            return BadRequest(result);
        }

        [HttpPost("seller-order/{sellerOrderId}/status")]
        [Authorize(Policy = "AdminOrStaff")]
        public async Task<IActionResult> ChangeSellerOrderStatus(uint sellerOrderId, [FromBody] SellerOrderChangeStatusDto dto)
        {
            if (dto == null) return BadRequest("Thiếu dữ liệu.");
            if (dto.SellerOrderId == 0) dto.SellerOrderId = sellerOrderId;
            if (dto.SellerOrderId != sellerOrderId) return BadRequest("ID không khớp.");

            var isBackoffice =
                User.IsInRole(RoleConstant.Admin) ||
                User.Claims.Any(c => c.Type == ClaimTypes.Role && c.Value == RoleConstant.Admin) ||
                User.IsInRole(RoleConstant.Staff) ||
                User.Claims.Any(c => c.Type == ClaimTypes.Role && c.Value == RoleConstant.Staff);

            if (!isBackoffice) return Forbid();
            var result = await _service.ChangeSellerOrderStatus(dto, actorSellerId: null, actorIsAdmin: true);

            if (result.Result == Shared.Constants.ResultValue.Success) return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData) return NoContent();
            if (result.Result == Shared.Constants.ResultValue.ModificationError) return Conflict(result);
            if (result.Result == Shared.Constants.ResultValue.NoColumnChanged)
                return StatusCode(StatusCodes.Status304NotModified, result);
            return BadRequest(result);
        }

    }
}
