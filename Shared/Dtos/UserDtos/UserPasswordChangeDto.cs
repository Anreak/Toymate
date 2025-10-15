using System.ComponentModel.DataAnnotations;

namespace Shared.Dtos.UserDtos
{
    public class UserPasswordChangeDto
    {
        [Required]
        public string OldPassword { get; set; } = null!;

        [Required]
        public string NewPassword { get; set; } = null!;
    }
}
