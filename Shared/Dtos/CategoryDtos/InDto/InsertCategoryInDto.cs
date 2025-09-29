using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.CategoryDtos.InDto
{
    public class InsertCategoryInDto
    {
        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }
    }
}


