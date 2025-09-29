using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.OrderDtos
{
    public class OrderUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        public int ShippingAddressId { get; set; }

        public string? DiscountCodeApplied { get; set; }

        public decimal? DiscountAmountApplied { get; set; }

        public string? ReasonForCancelation { get; set; }
    }
}
