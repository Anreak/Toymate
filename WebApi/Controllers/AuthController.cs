using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using Shared.Constants;
using Shared.Dtos.AuthenticationDtos.InDto;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IAuthService authService, IAuthGoogleService authGoogleService) : ControllerBase
    {
        private readonly IAuthService _authService = authService;
        private readonly IAuthGoogleService _authGoogleService = authGoogleService;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            var result = await _authService.RegisterAsync(registerDto);

            if (result.Result != ResultValue.Success)
                return BadRequest(result);

            try
            {
                await _authService.SendEmailVerificationTokenAsync(registerDto.Email);
            }
            catch
            {
            }

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var result = await _authService.LoginAsync(loginDto);
            if (result.Result == ResultValue.Success) return Ok(result);
            return Unauthorized(result);
        }

        [HttpPost("send-verification-email")]
        public async Task<IActionResult> SendVerificationEmail([FromBody] EmailDto emailDto)
        {
            var result = await _authService.SendEmailVerificationTokenAsync(emailDto.Email);
            if (result.Result == ResultValue.Success) return Ok(result);
            return BadRequest(result);
        }

        [HttpGet("verify-email")]
        public async Task<IActionResult> VerifyEmail([FromQuery] VerifyEmailDto verifyEmailDto,
                                             [FromServices] IConfiguration cfg)
        {
            var result = await _authService.VerifyEmailAsync(verifyEmailDto.Token, verifyEmailDto.UserId);
            var webUrl = cfg.GetSection("SystemSettings")["WebClientUrl"]?.TrimEnd('/') ?? "/";

            if (result.Result == ResultValue.Success)
                return Redirect($"{webUrl}/Account/Verified?status=ok");

            return Redirect($"{webUrl}/Account/Verified?status=fail&msg={Uri.EscapeDataString(result.Message ?? "Verify failed")}");
        }


        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] EmailDto emailDto)
        {
            var result = await _authService.ForgotPasswordAsync(emailDto.Email);
            return Ok(result);
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto resetPasswordDto)
        {
            var result = await _authService.ResetPasswordAsync(resetPasswordDto.UserId, resetPasswordDto.Token, resetPasswordDto.NewPassword);
            if (result.Result == ResultValue.Success) return Ok(result);
            return BadRequest(result);
        }

        [HttpGet("google-login")]
        public async Task GoogleLogin()
        {
            await HttpContext.ChallengeAsync(GoogleDefaults.AuthenticationScheme,
                new AuthenticationProperties { RedirectUri = Url.Action("GoogleLoginCallback") });
        }

        [HttpGet("google-login-callback")]
        public async Task<IActionResult> GoogleLoginCallback()
        {
            var authenticateResult = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (!authenticateResult.Succeeded) return BadRequest("Google authentication failed.");

            var result = await _authGoogleService.HandleGoogleLoginAsync(authenticateResult.Principal);
            if (result.Result == ResultValue.Success) return Ok(result.Data);
            return BadRequest(result);
        }
    }
}
