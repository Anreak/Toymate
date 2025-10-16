using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.ProductDtos.InDto
{
    public class InsertProductInDto
    {
        [Required]
        public uint SellerId { get; set; }

        [Required]
        public uint CategoryId { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public decimal Weight { get; set; }
        public bool? IsAvailable { get; set; }
    }
}
