using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.AuthenticationDtos.InDto
{
    public class ResetPasswordDto
    {
        [Required]
        public string Token { get; set; } = null!;
        [Required]
        public Guid UserId { get; set; }

        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; } = null!;
    }
}
