namespace Shared.Dtos.ProductDtos.OutDto
{
    public class ProductViewOutDto
    {
        public int Id { get; set; }

        public int SellerId { get; set; }
        public string? SellerName { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int SoldItem { get; set; }

        public int Quantity { get; set; }
    }
}
