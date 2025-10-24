using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.OrderDtos;

namespace Services.Interfaces
{
    public interface IOrderService
    {
        IQueryable<OrderOutDto> GetAll();
        Task<BaseResponseDto> GetById(uint id);
        Task<BaseResponseDto> GetUserSellerOrders(Guid id);
        Task<BaseResponseDto> GetCost(OrderInsertDto entity);
        Task<BaseResponseDto> Insert(OrderInsertDto entity,string uId);
        Task<BaseResponseDto> GetOrders(string sellerId);
        Task<BaseResponseDto> Delete(uint id);
        BaseResponseDto GetSellerSellerOrders(string sellerId);
        Task<BaseResponseDto> GetSellerSellerOrdersById(string sellerId, uint SellerOrderId, List<string> Roles);
        Task<BaseResponseDto> ConfirmRequest(string SellerId, uint SellerOrderId);
        Task<BaseResponseDto> DenyOrder(string SellerId, uint SellerOrderId);
        Task<BaseResponseDto> CustmerChangeOrder(string userId, uint SellerOrderId, string OrderState);
        Task<BaseResponseDto> ChangeSellerOrderStatus(SellerOrderChangeStatusDto dto, string? actorSellerId, bool actorIsAdmin);

    }
}
