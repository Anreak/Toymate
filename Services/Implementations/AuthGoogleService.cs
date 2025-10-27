using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.AuthenticationDtos.OutDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementations
{
    public class AuthGoogleService : IAuthGoogleService
    {
        private readonly UserDAO _userDao;
        private readonly SellerDAO _sellerDAO;
        private readonly ITokenService _tokenService;


        private const int Iterations = 1000000;
        private const int HashSize = 64;

        public AuthGoogleService(UserDAO userDao, ITokenService tokenService, SellerDAO sellerDAO)
        {
            _userDao = userDao;
            _tokenService = tokenService;
            _sellerDAO = sellerDAO;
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
                CreatePasswordHash(Guid.NewGuid().ToString(),out string hashed, out string salted);
                user = new User
                {
                    Email = email,
                    UserName = userName,
                    IsActive = true, 
                    
                    PasswordHash = hashed,
                    PasswordSalt = salted ,
                    Roles = new List<Role>
                    {
                        new Role { Name = RoleConstant.User }
                    },
                };
                await _userDao.AddUser(user);
            }

            // Generate a JWT for the user
            var token = _tokenService.CreateToken(user);
            baseResponse.Result = ResultValue.Success;
            var sellerDetail = await _sellerDAO.GetByUserId(user.Id, true);
            baseResponse.Data = new LoginResponseDto()
            {
                Role = user.Roles.First().Name,
                Token = token,
                UserId = user.Id,
                IsSellerVerified = sellerDetail != null ? sellerDetail.Sellerdetail != null ? sellerDetail.Sellerdetail.IsVerified : null : null
            };
            return baseResponse;
        }

        private static void CreatePasswordHash(string password, out string passwordHash, out string passwordSalt)
        {
            byte[] saltBytes = RandomNumberGenerator.GetBytes(16);
            passwordSalt = Convert.ToBase64String(saltBytes);

            using var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                saltBytes,
                Iterations,
                HashAlgorithmName.SHA512
            );
            byte[] hashBytes = pbkdf2.GetBytes(HashSize);
            passwordHash = Convert.ToBase64String(hashBytes);
        }
    }
}
