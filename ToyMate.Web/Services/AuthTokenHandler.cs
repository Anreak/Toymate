using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;

namespace ToyMate.Web.Services
{
    public class AuthTokenHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _ctx;
        public AuthTokenHandler(IHttpContextAccessor ctx) => _ctx = ctx;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var token = _ctx.HttpContext?.Request.Cookies["tm_token"];
            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return base.SendAsync(request, ct);
        }
    }
}
