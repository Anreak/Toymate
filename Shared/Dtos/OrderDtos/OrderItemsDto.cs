using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.OrderDtos
{


    public class OrderItemsDto
    {
        [Required]
        public uint ProductId { get; set; }
        [Required]
        public uint Quantity { get; set; }
    }
}
