using Shared.Dtos;
using System.Security.Claims;

namespace Services.Interfaces
{
    public interface IAuthGoogleService
    {
        Task<BaseResponseDto> HandleGoogleLoginAsync(ClaimsPrincipal userClaims);
    }
}
