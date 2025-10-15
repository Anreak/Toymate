using DAL.Models;
using Services.Interfaces;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using DAL.Implementations;
using System.Security.Cryptography;

namespace Services.Implementations
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;
        private readonly VerificationTokenDAO _verificationTokenDao;

        public TokenService(IConfiguration config, VerificationTokenDAO verificationTokenDao)
        {
            _config = config;
            _verificationTokenDao = verificationTokenDao;
        }

        public string CreateToken(User user)
        {
            var sellerId = user.Seller != null ? user.Seller.Id.ToString() : string.Empty;

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, sellerId),
            };


            // Add a claim for each role the user has
            foreach (var roleName in user.Roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, roleName.Name));
            }

            var keyBytes = Encoding.UTF8.GetBytes(_config["Jwt:Key"]!);
            var key = new SymmetricSecurityKey(keyBytes);

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = creds,
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public async Task<(string PlainToken, string HashedToken)> GenerateEmailVerificationToken(Guid userId)
        {
            string plainToken = Guid.NewGuid().ToString();
            string hashedToken = CreateTokenHash(plainToken);

            var verificationToken = new Verificationtoken
            {
                UserId = userId,
                Token = hashedToken,
                TokenType = "EmailVerification",
                ExpiresAt = DateTime.UtcNow.AddMinutes(30)
            };
            await _verificationTokenDao.AddVerificationToken(verificationToken);
            return (plainToken, hashedToken);
        }

        public async Task<(string PlainToken, string HashedToken)> GeneratePasswordResetToken(Guid userId)
        {
            string plainToken = Guid.NewGuid().ToString();
            string hashedToken = CreateTokenHash(plainToken);

            var verificationToken = new Verificationtoken
            {
                UserId = userId,
                Token = hashedToken,
                TokenType = "PasswordReset",
                ExpiresAt = DateTime.UtcNow.AddHours(1)
            };
            await _verificationTokenDao.AddVerificationToken(verificationToken);
            return (plainToken, hashedToken);
        }

        private string CreateTokenHash(string token)
        {
            var secretB64 = _config.GetSection("SystemSettings")["SecretKey"]!;
            using var hmac = new HMACSHA512(Convert.FromBase64String(secretB64));
            var hashedTokenBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(token));
            return Convert.ToBase64String(hashedTokenBytes);
        }
    }
}
