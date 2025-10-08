using ToyMate.Web.Models.Dtos;

namespace ToyMate.Web.Services
{
    public class SellerProductForm
    {
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public uint CategoryId { get; set; }
        public bool IsAvailable { get; set; } = true;
        public string? Description { get; set; }
    }

    public class SellerProductClient
    {
        private readonly IApiClient _api;
        private readonly IUrlBuilder _url;
        public SellerProductClient(IApiClient api, IUrlBuilder url) { _api = api; _url = url; }

        public async Task<List<ProductCardDto>> ListAsync()
        {
            var raw = await _api.GetAsync<List<ApiProduct>>("/api/Product");
            if (raw == null) return new();
            return raw.Select(p => new ProductCardDto(
                (uint)p.Id, p.Name, p.Price, "/images/placeholder.jpg", "", 0, p.SoldItem, (uint)p.CategoryId
            )).ToList();
        }

        public async Task<SellerProductForm?> GetAsync(int id)
        {
            var res = await _api.GetAsync<ApiResponse<ApiProduct>>($"/api/Product/GetById/{id}");
            var p = res?.Data;
            if (p == null) return null;
            return new SellerProductForm
            {
                Name = p.Name,
                Price = p.Price,
                CategoryId = (uint)p.CategoryId,
                IsAvailable = true
            };
        }

        public Task<bool> CreateAsync(SellerProductForm f)
            => _api.PostAsync<object>("/api/Product", new
            {
                name = f.Name,
                price = f.Price,
                categoryId = f.CategoryId,
                isAvailable = f.IsAvailable,
                description = f.Description
            }) is null ? Task.FromResult(false) : Task.FromResult(true);

        public Task<bool> UpdateAsync(int id, SellerProductForm f)
            => _api.PutAsync<object>("/api/Product", new
            {
                id,
                name = f.Name,
                price = f.Price,
                categoryId = f.CategoryId,
                isAvailable = f.IsAvailable,
                description = f.Description
            }) is null ? Task.FromResult(false) : Task.FromResult(true);

        public Task DeleteAsync(uint id) => _api.DeleteAsync($"/api/Product/{id}");

        public async Task<List<string>> ImagesAsync(int productId)
        {
            var imgRes = await _api.GetAsync<ApiResponse<List<ApiImage>>>($"/api/Product/GetImagesById/{productId}");
            var imgs = imgRes?.Data ?? new List<ApiImage>();
            return imgs
                .OrderBy(x => x.DisplayOrder ?? int.MaxValue)
                .Select(x => _url.Image(x.ImageUrl))
                .ToList();
        }

        public async Task<bool> UploadImageAsync(int productId, IFormFile file)
        {
            using var s = file.OpenReadStream();
            await _api.PostMultipartAsync<object>($"/api/Product/upload/{productId}", s, file.FileName, "file");
            return true;
        }
    }
}
