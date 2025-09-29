using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.DiscountDtos.InDto
{
    public class InsertDiscountInDto
    {
        [Required]
        public string Code { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        // Allowed: 'Percentage','FixedAmount','FreeShipping' per DB enum
        public string DiscountType { get; set; } = null!;

        [Required]
        public decimal Value { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public decimal? MinimumOrderAmount { get; set; }

        public int? MaximumUses { get; set; }

        public bool? IsActive { get; set; }
    }
}


