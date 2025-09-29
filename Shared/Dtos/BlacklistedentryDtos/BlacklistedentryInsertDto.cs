using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.BlacklistedentryDtos
{
    public class BlacklistedentryInsertDto
    {
        [Required]
        public string EntryType { get; set; } = null!;

        [Required]
        public string Value { get; set; } = null!;

        [Required]
        public string? Reason { get; set; }
    }
}
