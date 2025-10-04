using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.ReviewDtos.InDto
{
    public class UpdateReviewInDto
    {
        [Required]
        public uint Id { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        public int Rating { get; set; }

        public string? Comment { get; set; }
    }
}


