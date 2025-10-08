using Microsoft.Extensions.Options;

namespace ToyMate.Web.Services
{
    public interface IUrlBuilder { string Image(string? pathOrUrl); }

    public sealed class UrlBuilder : IUrlBuilder
    {
        private readonly string _base;
        public UrlBuilder(IOptions<ApiOptions> opt)
        {
            var o = opt.Value;
            _base = (string.IsNullOrWhiteSpace(o.PublicBaseUrl) ? o.BaseUrl : o.PublicBaseUrl)!.TrimEnd('/');
        }

        public string Image(string? v)
        {
            if (string.IsNullOrWhiteSpace(v)) return "/images/placeholder.jpg";

            if (Uri.TryCreate(v, UriKind.Absolute, out _)) return v!;

            var path = v!.TrimStart('/');

            if (!path.StartsWith("ProductImages/", StringComparison.OrdinalIgnoreCase))
            {
                path = "ProductImages/" + path;
            }

            return $"{_base}/{path}";
        }
    }
}
