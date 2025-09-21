using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.AuthenticationDtos.InDto
{
    public class LoginDto
    {
        [Required]
        public string Email { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;
    }
}
