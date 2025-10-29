using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.OrderDtos
{
    public class SellerOrderByIdOutDtos
    {
        public uint Id { get; set; }

        public uint SellerId { get; set; }

        public decimal ShippingFee { get; set; }

        public string SellerOrderStatus { get; set; } = null!;

        public decimal TotalSellerAmount { get; set; }

        public DateTime CreatedAt { get; set; }
        public string TrackingCode { get; set; } = null!;

        public DateTime? ConfirmedAt { get; set; }
        public string DelveringDate { get; set; }
        public string PickingDate { get; set; }
        public List<OrderItemBySellerOrderOutDtos> OrderItems { get; set; } = new List<OrderItemBySellerOrderOutDtos>();

    }
    public class OrderItemBySellerOrderOutDtos
    {
        public uint Id { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal Price { get; set; }
        public uint Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public string? ImageUrl { get; set; }
    }
}
