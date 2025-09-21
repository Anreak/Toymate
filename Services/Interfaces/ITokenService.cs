using DAL.Models;

namespace Services.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(User user);
        Task<(string PlainToken, string HashedToken)> GenerateEmailVerificationToken(Guid userId);
        Task<(string PlainToken, string HashedToken)> GeneratePasswordResetToken(Guid userId);
    }
}
