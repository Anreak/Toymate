using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.OrderDtos
{
    public class OrderInsertDto
    {

        [Required]
        public uint ShippingAddressId { get; set; }

        public string? DiscountCodeApplied { get; set; }

        [Required]
        public List<OrderItemsDto> OrderItems { get; set; }
    }
}
