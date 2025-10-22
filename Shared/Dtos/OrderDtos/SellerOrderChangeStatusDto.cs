using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.OrderDtos
{
    public class SellerOrderChangeStatusDto
    {
        [Required]
        public uint SellerOrderId { get; set; }

        [Required, MinLength(2)]
        public string NewStatus { get; set; } = null!;

        public string? Note { get; set; }
    }
}
