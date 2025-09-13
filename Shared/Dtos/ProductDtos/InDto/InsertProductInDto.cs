namespace Shared.Dtos.ProductDtos.InDto
{
    public class InsertProductInDto
    {
        public int SellerId { get; set; }

        public int CategoryId { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int SoldItem { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool? IsAvailable { get; set; }
    }
}
