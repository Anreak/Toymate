using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.DiscountDtos.InDto
{
    public class UpdateDiscountInDto
    {
        [Required]
        public uint Id { get; set; }

        [Required]
        public string Code { get; set; } = null!;

        [Required]
        public string? Description { get; set; }

        [Required]
        public string DiscountType { get; set; } = null!;

        [Required]
        public decimal Value { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public decimal? MinimumOrderAmount { get; set; }

        public int? MaximumUses { get; set; }

        public int CurrentUses { get; set; }

        public bool? IsActive { get; set; }
    }
}


