using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class VerificationTokenDAO(MarketplaceDbContext dbContext)
    {
        public async Task AddVerificationToken(Verificationtoken token)
        {
            await dbContext.Verificationtokens.AddAsync(token);
            await dbContext.SaveChangesAsync();
        }

        public async Task<Verificationtoken?> GetVerificationTokenByTokenAndUserId(string token, Guid userId)
        {
            return await dbContext.Verificationtokens
                .FirstOrDefaultAsync(t => t.Token == token && t.UserId==userId);
        }

        public async Task UpdateVerificationToken(Verificationtoken token)
        {
            dbContext.Verificationtokens.Update(token);
            await dbContext.SaveChangesAsync();
        }
    }
}
