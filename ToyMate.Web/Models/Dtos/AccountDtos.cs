namespace ToyMate.Web.Models.Dtos
{
    public record RegisterReq(string UserName, string Email, string Password);
    public record ProfileDto(string UserId, string UserName, string Email, string? PhoneNumber);
}
