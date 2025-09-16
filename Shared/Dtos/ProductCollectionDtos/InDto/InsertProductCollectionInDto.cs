namespace Shared.Dtos.ProductCollectionDtos.InDto
{
    public class InsertProductCollectionInDto
    {
        public int SellerId { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }
    }
}


