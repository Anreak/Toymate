using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.CategoryDtos.InDto
{
    public class UpdateCategoryInDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }
    }
}


