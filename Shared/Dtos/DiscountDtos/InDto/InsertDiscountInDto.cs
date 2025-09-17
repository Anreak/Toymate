namespace Shared.Dtos.DiscountDtos.InDto
{
    public class InsertDiscountInDto
    {
        public string Code { get; set; } = null!;

        public string? Description { get; set; }

        // Allowed: 'Percentage','FixedAmount','FreeShipping' per DB enum
        public string DiscountType { get; set; } = null!;

        public decimal Value { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal? MinimumOrderAmount { get; set; }

        public int? MaximumUses { get; set; }

        public bool? IsActive { get; set; }
    }
}


