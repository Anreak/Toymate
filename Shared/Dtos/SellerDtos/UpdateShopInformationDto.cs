namespace Shared.Dtos.SellerDtos
{
    public class UpdateShopInformationDto
    {
        public string ShopName { get; set; } = null!;

        public string? Description { get; set; }

        public string? ReceiptEmail { get; set; }
    }
}
