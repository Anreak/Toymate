using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Dtos;
using Shared.Dtos.SellerDtos;
using Shared.Dtos.UserDtos;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http; // Needed for IFormFile and Path
using System.IO; // Needed for Path

namespace WebApi.Controllers
{
    // Base route is now "api/seller"
    [Route("api/[controller]/")] 
    [ApiController]
    public class SellerController : ControllerBase
    {
        private readonly ISellerService _sellerService;
        private readonly IImageService _imageService;
        // Defined the max file size in MB for clarity
        private const int MaxFileSizeInMB = 5; 
        private const long MaxFileSizeInBytes = MaxFileSizeInMB * 1024 * 1024;

        public SellerController(ISellerService sellerService, IImageService imageService)
        {
            _sellerService = sellerService;
            _imageService = imageService;
        }

        // --- AUTHENTICATED SELLER ACTIONS (OPERATING ON SELF) ---
        
        // PUT /api/seller/info - Update bank/security information
        [HttpPut("info")]
        [Authorize(Policy = "Seller")]
        public async Task<ActionResult<BaseResponseDto>> AlterInformationBank([FromBody] SellerSecuredDto dto)
        {
            // Use ClaimTypes.NameIdentifier for the secure ID
            var sellerId = User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrEmpty(sellerId)) return Unauthorized();

            var result = await _sellerService.AlterInformationBank(dto, sellerId);
            if (result == null)
                return BadRequest(result);
            if (result.Result == Shared.Constants.ResultValue.Unauthorized)
                return Unauthorized(result);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            else
                return BadRequest(result);
        }

        // POST /api/seller/create - Create new shop for the authenticated user
        [HttpPost("create")]
        [Authorize]
        public async Task<ActionResult<BaseResponseDto>> CreateNewShop([FromBody] InsertSellerDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            
            var result = await _sellerService.CreateNewShop(dto, userId);
            if (result == null)
                return BadRequest(result);
            if (result.Result == Shared.Constants.ResultValue.Unauthorized)
                return Unauthorized(result);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            else
                return BadRequest(result);
        }

        // GET /api/seller/shop - Get shop details for the authenticated user
        // Using NameIdentifier consistently
        [HttpGet("shop/{sellerId}")]
        public async Task<ActionResult<BaseResponseDto>> GetSeller(uint sellerId)
        {
            var result = await _sellerService.GetSeller(sellerId);
            if (result == null)
                return BadRequest(result);
            if (result.Result == Shared.Constants.ResultValue.Unauthorized)
                return Unauthorized(result);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            else
                return BadRequest(result);
        }



        // GET /api/seller/shop - Get shop details for the authenticated user
        // Using NameIdentifier consistently
        [HttpGet("shop/")]
        [Authorize(Policy = "Seller")]
        public async Task<ActionResult<BaseResponseDto>> GetSeller()
        {
            var id = User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrEmpty(id) || !uint.TryParse(id,out uint sId)) return Unauthorized();

            var result = await _sellerService.GetSeller(sId);
            if (result == null)
                return BadRequest(result);
            if (result.Result == Shared.Constants.ResultValue.Unauthorized)
                return Unauthorized(result);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            else
                return BadRequest(result);
        }

        // PUT /api/seller/shop/info - Update general shop information
        [HttpPut("shop/info")]
        [Authorize(Policy = "Seller")]
        public async Task<ActionResult<BaseResponseDto>> UpdateShopInformation([FromBody] UpdateShopInformationDto dto)
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(id)) return Unauthorized();

            var result = await _sellerService.UpdateShopInformation(dto, id);
            if (result == null)
                return BadRequest(result);
            if (result.Result == Shared.Constants.ResultValue.Unauthorized)
                return Unauthorized(result);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            else
                return BadRequest(result);
        }

        // PUT /api/seller/shop/address - Update seller/shop address (Changed from POST to PUT/PATCH)
        // Note: I assumed UpdateSellerAddress handles setting the user ID within the service or DTO.
        [HttpPut("shop/address")]
        [Authorize(Policy = "Seller")]
        public async Task<ActionResult<BaseResponseDto>> UpdateShopAddress([FromBody] UserAddressDto dto)
        {

            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(id)) return Unauthorized();

            var result = await _sellerService.UpdateSellerAddress(dto);
            if (result == null)
                return BadRequest(result);
            if (result.Result == Shared.Constants.ResultValue.Unauthorized)
                return Unauthorized(result);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            else
                return BadRequest(result);
        }
        
        // POST /api/seller/shop/address - Add a new seller address
        [HttpPost("shop/address")]
        [Authorize(Policy = "Seller")]
        public async Task<ActionResult<BaseResponseDto>> AddSellerAddress([FromBody] UserAddressDto userAddressInDto)
        {
            // DTO may need the userId, depending on service implementation
            var result = await _sellerService.AddSellerAddress(userAddressInDto);
            if (result == null)
                return BadRequest(result);
            if (result.Result == Shared.Constants.ResultValue.Unauthorized)
                return Unauthorized(result);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            else
                return BadRequest(result);
        }

        //// GET /api/seller/financial - Get financial info for the authenticated seller
        //[HttpGet("financial")]
        //[Authorize(Policy = "SellerOrAdminOrStaff")]
        //public async Task<ActionResult<BaseResponseDto>> GetSellerFinancial()
        //{
        //    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    if (string.IsNullOrEmpty(userId)) return Unauthorized();

        //    var result = await _sellerService.GetSellerFinancial(userId);
        //    if (result == null)
        //        return BadRequest(result);
        //    if (result.Result == Shared.Constants.ResultValue.Unauthorized)
        //        return Unauthorized(result);
        //    if (result.Result == Shared.Constants.ResultValue.Success)
        //        return Ok(result);
        //    if (result.Result == Shared.Constants.ResultValue.NoData)
        //        return NoContent();
        //    else
        //        return BadRequest(result);
        //}

        // GET /api/seller/products - Get all products for the authenticated seller
        // Action and service method renamed to be Async
        [HttpGet("products")]
        [Authorize(Policy = "Seller")]
        public async Task<ActionResult<BaseResponseDto>> GetAllProductsForSeller()
        {
            var id = User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrEmpty(id)) return Unauthorized();

            // Awaiting the service call to prevent blocking I/O
            var result = await _sellerService.GetAllProductsForSeller(id);
            if (result == null)
                return BadRequest(result);
            if (result.Result == Shared.Constants.ResultValue.Unauthorized)
                return Unauthorized(result);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            else
                return BadRequest(result);
        }

        [HttpPost("upload/")]
        [Authorize(Policy = "Seller")]
        public async Task<ActionResult<BaseResponseDto>> AddUserID( IFormFile file, bool front)
        {
            var sellerId = User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrEmpty(sellerId)) return Unauthorized();

            if (file == null || file.Length == 0)
                return BadRequest("File is required.");
            
            if (file.Length > MaxFileSizeInBytes) 
            {
                return BadRequest($"File size exceeds the {MaxFileSizeInMB}MB limit.");
            }
            
            using (var fileStream = file.OpenReadStream())
            {
                var result = await _sellerService.AddUserID(fileStream, file.FileName, file.ContentType, front, sellerId);

                if (result == null)
                    return BadRequest(result);
                if (result.Result == Shared.Constants.ResultValue.Unauthorized)
                    return Unauthorized(result);
                if (result.Result == Shared.Constants.ResultValue.Success)
                    return Ok(result);
                if (result.Result == Shared.Constants.ResultValue.NoData)
                    return NoContent();
                else
                    return BadRequest(result);
            }
        }
        
        // POST /api/seller/verification-request - Request verification (Changed to POST on sub-resource)
        // Since this is a self-action, sellerId is retrieved from claims
        [HttpPost("verification-request")]
        [Authorize(Policy = "Seller")]
        public async Task<ActionResult<BaseResponseDto>> SellerRequestVerified()
        {
            var sellerId = User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrEmpty(sellerId)) return Unauthorized();

            var result = await _sellerService.SellerRequestVerified(sellerId);
            if (result == null)
                return BadRequest(result);
            if (result.Result == Shared.Constants.ResultValue.Unauthorized)
                return Unauthorized(result);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            else
                return BadRequest(result);
        }

        // --- PUBLIC / ADMIN ACTIONS (OPERATING ON OTHER SELLERS) ---

        // GET /api/seller/all?getPendingVerified=false - Get all sellers (likely admin-only)
        [HttpGet("all")]
        [Authorize(Policy = "AdminOrStaff")]
        public ActionResult<BaseResponseDto> GetAllSellersAsync(int pageNumber, int pageSize,[FromQuery] bool getPendingVerified = false)
        {
            var result =  _sellerService.GetAllSellers(pageNumber, pageSize,getPendingVerified);
            if (result == null)
                return BadRequest(result);
            if (result.Result == Shared.Constants.ResultValue.Unauthorized)
                return Unauthorized(result);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            else
                return BadRequest(result);
        }

        // GET /api/seller/{sellerId}/detailed - Get detailed seller information
        [HttpGet("{sellerId}/detailed")]
        [Authorize(Policy = "AdminOrStaff")]
        public async Task<ActionResult<BaseResponseDto>> GetDetailedSellerAsync(string sellerId)
        {
            var result = await _sellerService.GetDetailedSeller(sellerId);
            if (result == null)
                return BadRequest(result);
            if (result.Result == Shared.Constants.ResultValue.Unauthorized)
                return Unauthorized(result);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            else
                return BadRequest(result);
        }

        // GET /api/seller/{sellerId}/verification-request - Get pending verification request details (likely admin-only)
        [HttpGet("{sellerId}/verification-request")]
        [Authorize(Policy = "AdminOrStaff")]
        public async Task<ActionResult<BaseResponseDto>> GetSellerVerifiedRequestAsync(string sellerId)
        {
            var result = await _sellerService.GetSellerVerifiedRequest(sellerId);
            if (result == null)
                return BadRequest(result);
            if (result.Result == Shared.Constants.ResultValue.Unauthorized)
                return Unauthorized(result);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            else
                return BadRequest(result);
        }

        // PUT /api/seller/{sellerId}/verify?state=... - Admin action to verify a seller (likely admin-only)
        [HttpPut("{sellerId}/verify")]
        [Authorize(Policy = "AdminOrStaff")]
        public async Task<ActionResult<BaseResponseDto>> VerifySellerAsync(string sellerId, [FromQuery] uint state)
        {
            var result = await _sellerService.VerifySeller(sellerId, state);
            if (result == null)
                return BadRequest(result);
            if (result.Result == Shared.Constants.ResultValue.Unauthorized)
                return Unauthorized(result);
            if (result.Result == Shared.Constants.ResultValue.Success)
                return Ok(result);
            if (result.Result == Shared.Constants.ResultValue.NoData)
                return NoContent();
            else
                return BadRequest(result);
        }
        
        // GET /api/seller/verify-images?fileName=... - Get image for verification (likely admin-only)
        [HttpGet("verify-images")]
        [Authorize(Policy = "AdminOrStaff")]
        public async Task<IActionResult> GetImageForVerificationAsync([FromQuery] string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return NotFound();
            }

            var decryptedStream = await _imageService.GetDecryptedImageStreamAsync(fileName);

            if (decryptedStream == null)
            {
                return NotFound();
            }
    
            return File(decryptedStream, "image/png");
        }
    }
}