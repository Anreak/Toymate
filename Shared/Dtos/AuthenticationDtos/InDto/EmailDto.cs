using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.AuthenticationDtos.InDto
{
    public class EmailDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
    }

}
