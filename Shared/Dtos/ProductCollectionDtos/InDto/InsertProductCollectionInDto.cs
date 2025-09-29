using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.ProductCollectionDtos.InDto
{
    public class InsertProductCollectionInDto
    {
        [Required]
        public int SellerId { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        public List<int>? ProductIds { get; set; }
    }
}


