using ToyMate.Web.Models.Dtos;

namespace ToyMate.Web.Services
{
    public class AddressClient
    {
        private readonly IApiClient _api;
        private readonly ILogger<AddressClient> _logger;
        public AddressClient(IApiClient api, ILogger<AddressClient> logger)
        {
            _api = api; _logger = logger;
        }

        public Task<List<UserAddressDto>?> ListAsync()
            => _api.GetAsync<List<UserAddressDto>>("/api/UserAddresses");

        public Task<UserAddressDto?> GetAsync(uint id)
            => _api.GetAsync<UserAddressDto>($"/api/UserAddresses/{id}");

        public Task<bool> CreateAsync(UserAddressForm f)
            => _api.PostAsync<object>("/api/UserAddresses", f) is null
                ? Task.FromResult(false) : Task.FromResult(true);

        public Task<bool> UpdateAsync(uint id, UserAddressForm f)
            => _api.PutAsync<object>($"/api/UserAddresses/{id}", f) is null
                ? Task.FromResult(false) : Task.FromResult(true);

        public async Task<bool> DeleteAsync(uint id)
        {
            try { await _api.DeleteAsync($"/api/UserAddresses/{id}"); return true; }
            catch (Exception ex) { _logger.LogWarning(ex, "Delete address fail"); return false; }
        }

        public Task<bool> SetDefaultAsync(uint id)
            => _api.PostAsync<object>($"/api/UserAddresses/{id}/default", new { }) is null
                ? Task.FromResult(false) : Task.FromResult(true);

        public async Task<List<UserAddressDto>> SafeListAsync()
        {
            try
            {
                var real = await ListAsync();
                if (real != null) return real;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "List address fallback demo");
            }

            return new List<UserAddressDto>
            {
                new(1, "12 Nguyễn Trãi", "Hà Nội", "Thanh Xuân", "Khương Trung", "Anh A", "0900000001", true),
                new(2, "99 Võ Văn Ngân", "TP.HCM", "Thủ Đức", "Linh Chiểu", "Chị B", "0900000002", false)
            };
        }
    }
}
