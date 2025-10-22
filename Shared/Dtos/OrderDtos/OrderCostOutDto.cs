
namespace Shared.Dtos.OrderDtos
{
    public class OrderCostOutDto
    {
        public decimal Price { get; set; }
        public decimal ShippingFees { get; set; }
        public decimal DiscountedPrice { get; set; }
        public decimal FinalPrice { get; set; }
        public List<SellerOrderCostOutDto> OrderSeller { get; set; } = new List<SellerOrderCostOutDto>();
    }
    public class SellerOrderCostOutDto
    {
        public uint SellerId { get; set; }
        public string? SellerName { get; set; }
        public decimal ShippingFees { get; set; }
        public decimal Price { get; set; }
        public DateTime EstimatedStartReceiveDate { get; set; }
        public DateTime EstimatedEndReceiveDate { get; set; }
        public List<OrderItemsDto> SellerOrderItems { get; set; } = new List<OrderItemsDto>();
    }


}
