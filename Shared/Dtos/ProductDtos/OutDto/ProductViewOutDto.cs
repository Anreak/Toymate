namespace Shared.Dtos.ProductDtos.OutDto
{
    public class ProductViewOutDto
    {
        public uint Id { get; set; }

        public uint SellerId { get; set; }
        public string? SellerName { get; set; }
        public uint CategoryId { get; set; }
        public string? CategoryName { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public uint SoldItem { get; set; }

        public uint Quantity { get; set; }
        public decimal Weight { get; set; }
        public bool? IsAvailable { get; set; }
        public bool? IsBanned { get; set; }

        public List<ProductImagesOutDto> Images { get; set; }
    }

    public class ProductImagesOutDto
    {
        public uint Id { get; set; }

        public string ImageUrl { get; set; } = null!;

        public uint DisplayOrder { get; set; }
    }
}
