using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos.UserDtos
{
    public class UserProfileUpdateDto
    {
        public string Email { get; set; } = null!;
        public string? UserName { get; set; }

        public string? PhoneNumber { get; set; }

    }
}
