namespace Shared.Dtos.ProductImageDtos.InDto
{
    public class UpdateProductImageInDto
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public string ImageUrl { get; set; } = null!;

        public int DisplayOrder { get; set; }
    }
}


