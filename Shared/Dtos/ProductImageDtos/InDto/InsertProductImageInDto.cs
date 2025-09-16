namespace Shared.Dtos.ProductImageDtos.InDto
{
    public class InsertProductImageInDto
    {
        public int ProductId { get; set; }

        public string ImageUrl { get; set; } = null!;

        public int DisplayOrder { get; set; }
    }
}


