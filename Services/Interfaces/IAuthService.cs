using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.AuthenticationDtos.InDto;
using Shared.Dtos.AuthenticationDtos.OutDto;

namespace Services.Interfaces
{
    public interface IAuthService
    {
        Task<BaseResponseDto> LoginAsync(LoginDto loginDto);
        Task<BaseResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<BaseResponseDto> VerifyEmailAsync(string token, Guid userId);
        Task<BaseResponseDto> ForgotPasswordAsync(string email);
        Task<BaseResponseDto> ResetPasswordAsync(Guid userId, string token, string newPassword);
        Task<BaseResponseDto> SendEmailVerificationTokenAsync(string email);
        Task<User> AddUserAsync(string userName, string email, string password, bool isStaff = false);
    }
}
