namespace Shared.Dtos.ProductDtos.InDto
{
    public class ProductImagesOutDto
    {
        public uint Id { get; set; }

        public uint ProductId { get; set; }

        public string ImageUrl { get; set; } = null!;

        public uint DisplayOrder { get; set; }
    }
}
