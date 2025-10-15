namespace Shared.Dtos.UserDtos
{
    public class UserOutDto
    {
        public Guid Id { get; set; }

        public string UserName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public DateTime? LastLogin { get; set; }

        public bool? IsActive { get; set; }

        public bool IsBlacklisted { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
    }
}
