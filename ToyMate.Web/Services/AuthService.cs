using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace ToyMate.Web.Services
{
    public class AuthService : IAuthService
    {
        private readonly IApiClient _api;
        private readonly IHttpContextAccessor _ctx;

        public AuthService(IApiClient api, IHttpContextAccessor ctx)
        {
            _api = api; _ctx = ctx;
        }

        public async Task<(bool ok, string? message)> RegisterAsync(string userName, string email, string password)
        {
            var res = await _api.PostRawAsync("/api/auth/register", new { userName, email, password });
            if (res.IsSuccessStatusCode) return (true, null);

            var txt = await res.Content.ReadAsStringAsync();
            try
            {
                using var doc = JsonDocument.Parse(txt);
                var root = doc.RootElement;
                string? msg = root.TryGetProperty("message", out var m) ? m.GetString() : null;
                return (false, msg ?? "Registration failed.");
            }
            catch { return (false, "Registration failed."); }
        }

        public async Task<bool> SignInAsync(string email, string password)
        {
            var res = await _api.PostRawAsync("/api/auth/login", new { email, password });
            if (!res.IsSuccessStatusCode) return false;

            var json = await res.Content.ReadAsStringAsync();
            var token = TryExtractToken(json);
            if (string.IsNullOrWhiteSpace(token)) return false;

            var http = _ctx.HttpContext!;
            http.Response.Cookies.Append("tm_token", token!, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });

            // Tạo identity tạm (khi có /me thì thay bằng claims thật)
            var claims = new List<Claim> { new(ClaimTypes.Email, email) };
            if (email.Contains("admin", StringComparison.OrdinalIgnoreCase)) claims.Add(new Claim(ClaimTypes.Role, "admin"));
            else if (email.Contains("staff", StringComparison.OrdinalIgnoreCase)) claims.Add(new Claim(ClaimTypes.Role, "staff"));
            else if (email.Contains("seller", StringComparison.OrdinalIgnoreCase)) claims.Add(new Claim(ClaimTypes.Role, "seller"));
            else claims.Add(new Claim(ClaimTypes.Role, "buyer"));

            var id = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(id),
                new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7) });

            return true;
        }

        public async Task SignOutAsync()
        {
            var http = _ctx.HttpContext!;
            http.Response.Cookies.Delete("tm_token");
            await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        private static string? TryExtractToken(string json)
        {
            try
            {
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (root.TryGetProperty("data", out var data))
                {
                    if (data.ValueKind == JsonValueKind.String)
                        return data.GetString();
                    if (data.ValueKind == JsonValueKind.Object &&
                        data.TryGetProperty("token", out var tk))
                        return tk.GetString();
                }
                return null;
            }
            catch { return null; }
        }
    }
}
