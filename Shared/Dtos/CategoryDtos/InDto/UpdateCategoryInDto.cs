namespace Shared.Dtos.CategoryDtos.InDto
{
    public class UpdateCategoryInDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }
    }
}


