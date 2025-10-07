using ToyMate.Web.Models;
using ToyMate.Web.Models.Dtos;

namespace ToyMate.Web.Services
{
    public class OrderClient
    {
        private readonly IApiClient _api;
        public OrderClient(IApiClient api) { _api = api; }

        public Task<OrderSummaryDto?> CheckoutAsync(CheckoutRequest req)
            => _api.PostAsync<OrderSummaryDto>("/orders", req);

        public Task<PagedResult<OrderListItemDto>?> MyOrdersAsync(int page = 1)
            => _api.GetAsync<PagedResult<OrderListItemDto>>($"/orders/mine?page={page}");
    }
}
