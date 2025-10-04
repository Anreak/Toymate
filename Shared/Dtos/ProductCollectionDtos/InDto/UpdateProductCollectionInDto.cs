using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.ProductCollectionDtos.InDto
{
    public class UpdateProductCollectionInDto
    {
        [Required]
        public uint Id { get; set; }

        [Required]
        public int SellerId { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public List<int>? ProductIds { get; set; }
    }
}


