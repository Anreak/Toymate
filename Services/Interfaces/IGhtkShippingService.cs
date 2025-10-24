using DAL.Models;
using Shared.Dtos.OrderDtos;
using Shared.Dtos.ShipmentDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IGhtkShippingService
    {
        Task<decimal> CalculateShippingFeeAsync(
            Useraddress shippingAddress,
            IEnumerable<OrderItemsDto> orderItems,
            decimal subtotalAmount);
        Task<GhtkOrderDto> CreateGhtkOrderAsync(
            string SellerOrderId, // The internal ID of your order (Maps to "order.id")
            string customerName, // Maps to "order.name"
            string customerPhone, // Maps to "order.tel"
            uint shippingAddressId,
            IEnumerable<OrderItemsDto> orderItems,
            decimal totalOrderValue);
        Task<GhtkCancelResponse> CancelShipmentAsync(string trackingOrder);
    }
}
