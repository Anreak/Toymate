using ToyMate.Web.Models.Dtos;

namespace ToyMate.Web.Services
{
    public sealed class CatalogClient
    {
        private readonly IApiClient _api;
        private readonly IUrlBuilder _url;
        public CatalogClient(IApiClient api, IUrlBuilder url) { _api = api; _url = url; }

        public async Task<List<ProductCardDto>> SearchAsync()
        {
            var raw = await _api.GetAsync<List<ApiProduct>>("/api/Product");
            if (raw == null) return new();

            return raw.Select(p => new ProductCardDto(
                (uint)p.Id, p.Name, p.Price,
                "/images/placeholder.jpg",
                "", 0, p.SoldItem, (uint)p.CategoryId
            )).ToList();
        }

        public async Task<ProductDetailsDto?> GetDetailsAsync(int id)
        {
            var pRes = await _api.GetAsync<ApiResponse<ApiProduct>>($"/api/Product/GetById/{id}");
            var p = pRes?.Data;
            if (p == null) return null;

            var imgRes = await _api.GetAsync<ApiResponse<List<ApiImage>>>($"/api/Product/GetImagesById/{id}");
            var imgs = imgRes?.Data ?? new List<ApiImage>();

            var imageUrls = imgs
                .OrderBy(x => x.DisplayOrder ?? int.MaxValue)
                .Select(x => _url.Image(x.ImageUrl))
                .ToList();

            if (imageUrls.Count == 0)
                imageUrls = new List<string> { "/images/placeholder.jpg" };

            return new ProductDetailsDto(
                (uint)p.Id,
                p.Name,
                "",
                p.Price,
                "",
                0,
                (uint)p.CategoryId,
                imageUrls,
                0,
                0
            );
        }

        public async Task<List<CategoryDto>> CategoriesAsync()
        {
            var cats = await _api.GetAsync<List<ApiCategory>>("/api/Category");
            return (cats ?? new()).Select(c => new CategoryDto((uint)c.Id, c.Name)).ToList();
        }
    }
}
