using ToyMate.Web.Models.Dtos;

namespace ToyMate.Web.Services
{
    public class CartClient
    {
        private readonly IApiClient _api;
        public CartClient(IApiClient api) { _api = api; }

        public Task<CartDto?> GetAsync() => _api.GetAsync<CartDto>("/cart");
        public Task<CartDto?> AddAsync(uint productId, int qty) => _api.PostAsync<CartDto>("/cart/items", new { productId, qty });
        public Task<CartDto?> UpdateAsync(uint itemId, int qty) => _api.PutAsync<CartDto>($"/cart/items/{itemId}", new { qty });
        public Task RemoveAsync(uint itemId) => _api.DeleteAsync($"/cart/items/{itemId}");
    }
}
