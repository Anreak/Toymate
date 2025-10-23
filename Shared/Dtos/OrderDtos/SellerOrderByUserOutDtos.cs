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
        public string DelveringDate { get; set; }
        public string PickingDate { get; set; }
    }

}
