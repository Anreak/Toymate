namespace Shared.Dtos.AuthenticationDtos.OutDto
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = null!;
        public string Role { get; set; } = null!;
        public Guid UserId { get; set; } 
    }
}
