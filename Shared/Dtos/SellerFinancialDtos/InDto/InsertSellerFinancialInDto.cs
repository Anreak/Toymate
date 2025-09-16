namespace Shared.Dtos.SellerFinancialDtos.InDto
{
    public class InsertSellerFinancialInDto
    {
        public int SellerId { get; set; }

        public decimal CurrentBalance { get; set; }

        public decimal YtdRevenue { get; set; }
    }
}


