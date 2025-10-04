using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.OrderDtos
{
    public class OrderUpdateDto
    {
        [Required]
        public uint Id { get; set; }
        [Required]
        public string Status { get; set; }
    }
}
