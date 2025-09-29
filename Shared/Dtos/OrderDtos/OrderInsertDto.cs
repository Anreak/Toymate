using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.OrderDtos
{
    public class OrderInsertDto
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public int ShippingAddressId { get; set; }

        public string? DiscountCodeApplied { get; set; }

        public decimal? DiscountAmountApplied { get; set; }

        public string? ReasonForCancelation { get; set; }

        [Required]
        public List<OrderItemsDto> OrderItems { get; set; }
    }

    public class OrderItemsDto
    {
        [Required]
        public int ProductId { get; set; }
        [Required]
        public int Quantity { get; set; }
    }
}
