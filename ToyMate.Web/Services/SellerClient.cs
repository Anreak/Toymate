namespace ToyMate.Web.Services
{
    public record CreateShopReq(string ShopName, string? Description, string? ReceiptEmail);
    public record SellerInfoDto(uint Id, string ShopName, bool IsVerified, string? ReceiptEmail, string? Description);

    public class SellerClient
    {
        private readonly IApiClient _api;
        public SellerClient(IApiClient api) { _api = api; }

        public Task<bool> CreateShopAsync(string shopName, string? description = null, string? receiptEmail = null)
            => _api.PostAsync<object>("/api/Seller/create", new CreateShopReq(shopName, description, receiptEmail)) is null
               ? Task.FromResult(false) : Task.FromResult(true);

        public Task<SellerInfoDto?> GetMineAsync()
            => _api.GetAsync<SellerInfoDto>("/api/Seller");
    }
}
