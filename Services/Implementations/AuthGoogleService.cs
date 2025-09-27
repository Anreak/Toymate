using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Shared.Constants;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementations
{
    public class AuthGoogleService : IAuthGoogleService
    {
        private readonly UserDAO _userDao;
        private readonly ITokenService _tokenService;

        public AuthGoogleService(UserDAO userDao, ITokenService tokenService)
        {
            _userDao = userDao;
            _tokenService = tokenService;
        }

        public async Task<BaseResponseDto> HandleGoogleLoginAsync(ClaimsPrincipal userClaims)
        {
            var baseResponse = new BaseResponseDto();
            var email = userClaims.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(email))
            {
                baseResponse.Result = ResultValue.Failed;
                baseResponse.Message = "Email claim not found from Google.";
                return baseResponse;
            }

            var user = await _userDao.GetUserByEmail(email);

            if (user == null)
            {
                // Register a new user
                var userName = userClaims.FindFirst(ClaimTypes.Name)?.Value ?? email.Split('@')[0];
                user = new User
                {
                    Email = email,
                    UserName = userName,
                    IsActive = true, // Social logins are typically auto-verified
                    PasswordHash = "google", // Placeholder password hash
                    PasswordSalt = "google" // Placeholder password salt
                };
                await _userDao.AddUser(user);
            }

            // Generate a JWT for the user
            var token = _tokenService.CreateToken(user);
            baseResponse.Result = ResultValue.Success;
            baseResponse.Data = new { token, message = "Login successful." };
            return baseResponse;
        }
    }
}
