using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.AuthenticationDtos.InDto
{
    public class VerifyEmailDto
    {

        [Required]
        public string Token { get; set; } = null!;
        [Required]
        public Guid UserId { get; set; }
    }
}
