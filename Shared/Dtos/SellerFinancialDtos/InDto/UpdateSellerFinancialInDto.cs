namespace Shared.Dtos.SellerFinancialDtos.InDto
{
    public class UpdateSellerFinancialInDto
    {
        public int Id { get; set; }

        public int SellerId { get; set; }

        public decimal CurrentBalance { get; set; }

        public decimal YtdRevenue { get; set; }

        public DateTime LastUpdated { get; set; }
    }
}


