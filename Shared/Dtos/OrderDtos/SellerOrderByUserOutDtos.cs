namespace Shared.Dtos.OrderDtos
{
    public class SellerOrderByUserOutDtos
    {
        public uint Id { get; set; }

        public uint SellerId { get; set; }

        public decimal ShippingFee { get; set; }

        public string SellerOrderStatus { get; set; } = null!;

        public decimal TotalSellerAmount { get; set; }

        public DateTime CreatedAt { get; set; }
        public string TrackingCode { get; set; } = null!;

        public DateTime? ConfirmedAt { get; set; }
        public DateTime? PickingDate { get; set; }
        public DateTime? DelveringDate { get; set; }
        public List<OrderItemBySellerOrderOutDtos> OrderItems { get; set; } = new List<OrderItemBySellerOrderOutDtos>();
    }

    public class OrderItemBySellerOrderOutDtos
    {
        public uint Id { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal Price { get; set; }
        public uint Quantity { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
