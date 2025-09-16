namespace Shared.Dtos.ProductCollectionDtos.InDto
{
    public class UpdateProductCollectionInDto
    {
        public int Id { get; set; }

        public int SellerId { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }
    }
}


