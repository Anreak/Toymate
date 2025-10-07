using ToyMate.Web.Models.Dtos;

namespace ToyMate.Web.Services
{
    internal record ApiProduct(
        int Id,
        string Name,
        decimal Price,
        int SoldItem,
        int CategoryId
    );

    internal record ApiCategory(int Id, string Name);

    public class CatalogClient
    {
        private readonly IApiClient _api;
        public CatalogClient(IApiClient api) { _api = api; }

        public async Task<List<ProductCardDto>> SearchAsync()
        {
            var raw = await _api.GetAsync<List<ApiProduct>>("/api/Product");
            if (raw == null) return new();

            return raw.Select(p => new ProductCardDto(
                (uint)p.Id,
                p.Name,
                p.Price,
                "/images/placeholder.jpg",
                "",
                0,
                p.SoldItem,
                (uint)p.CategoryId
            )).ToList();
        }

        public async Task<ProductDetailsDto?> GetDetailsAsync(int id)  
        {
            var p = await _api.GetAsync<ApiProduct>($"/api/Product/{id}");
            if (p == null) return null;

            return new ProductDetailsDto(
                (uint)p.Id,
                p.Name,
                "",
                p.Price,
                "",
                0,
                (uint)p.CategoryId,
                new List<string> { "/images/placeholder.jpg" },
                0,
                0
            );
        }

        public async Task<List<CategoryDto>> CategoriesAsync()
        {
            var cats = await _api.GetAsync<List<ApiCategory>>("/api/Category");
            if (cats == null) return new();
            return cats.Select(c => new CategoryDto((uint)c.Id, c.Name)).ToList();
        }
    }
}
