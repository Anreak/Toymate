namespace ToyMate.Web.Services
{
    public interface IAuthService
    {
        Task<bool> SignInAsync(string email, string password);
        Task<(bool ok, string? message)> RegisterAsync(string userName, string email, string password);
        Task SignOutAsync();
    }
}
