using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace ToyMate.Web.Services
{
    /// <summary>
    /// MOCK: tạo cookie đăng nhập với role dựa theo email:
    /// - email chứa "admin"  => role admin
    /// - email chứa "staff"  => role staff
    /// - email chứa "seller" => role seller
    /// - còn lại             => role buyer
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IHttpContextAccessor _ctx;
        public AuthService(IHttpContextAccessor ctx) => _ctx = ctx;

        public async Task<bool> SignInAsync(string email, string password)
        {
            // TODO: sau này gọi WebApi để validate & lấy token/claims thật
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return false;

            var roles = new List<string>();
            var em = email.ToLowerInvariant();
            if (em.Contains("admin")) roles.Add("admin");
            else if (em.Contains("staff")) roles.Add("staff");
            else if (em.Contains("seller")) roles.Add("seller");
            else roles.Add("buyer");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Name, email),
                new Claim(ClaimTypes.Email, email),
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var id = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(id);

            await _ctx.HttpContext!.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                });

            return true;
        }

        public async Task SignOutAsync()
        {
            await _ctx.HttpContext!.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}
