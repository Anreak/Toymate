using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos;
using Shared.Dtos.SellerDtos;
using Shared.Dtos.UserDtos;
using System.Security.Claims;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SellerController : ControllerBase
    {
        private readonly ISellerService _sellerService;

        public SellerController(ISellerService sellerService)
        {
            _sellerService = sellerService;
        }

        [HttpPost("create")]
        public async Task<ActionResult<BaseResponseDto>> CreateNewShop([FromBody] InsertSellerDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _sellerService.CreateNewShop(dto, userId);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<BaseResponseDto>> GetSeller()
        {
            var id = User?.Identity?.Name;
            var result = await _sellerService.GetSeller(id);
            return Ok(result);
        }

        [HttpGet("/financial")]
        public async Task<ActionResult<BaseResponseDto>> GetSellerFinancial()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _sellerService.GetSellerFinancial(userId);
            return Ok(result);
        }

        [HttpPut("update-info")]
        public async Task<ActionResult<BaseResponseDto>> UpdateShopInformation([FromBody] UpdateShopInformationDto dto)
        {
            var id = User?.Identity?.Name;
            var result = await _sellerService.UpdateShopInformation(dto, id);
            return Ok(result);
        }

        [HttpGet("/products")]
        public ActionResult<BaseResponseDto> GetAllProductsForSeller()
        {
            var id = User?.Identity?.Name;
            var result = _sellerService.GetAllProductsForSeller(id);
            return Ok(result);
        }

        [HttpPost("address")]
        public async Task<ActionResult<BaseResponseDto>> AddSellerAddress([FromBody] UserAddressDto userAddressInDto)
        {
            var result = await _sellerService.AddSellerAddress(userAddressInDto);
            return Ok(result);
        }
    }
}