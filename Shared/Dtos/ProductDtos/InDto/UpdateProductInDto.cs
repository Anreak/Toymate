using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.ProductDtos.InDto
{
    public class UpdateProductInDto
    {
        [Required]
        public uint Id { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public decimal Weight { get; set; }
        [Required]
        public uint Quantity { get; set; }
        public bool? IsAvailable { get; set; }
    }
}
