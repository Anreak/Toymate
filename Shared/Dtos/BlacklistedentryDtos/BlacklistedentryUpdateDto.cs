using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.BlacklistedentryDtos
{
    public class BlacklistedentryUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string EntryType { get; set; } = null!;

        [Required]
        public string Value { get; set; } = null!;

        public string? Reason { get; set; }
    }
}
