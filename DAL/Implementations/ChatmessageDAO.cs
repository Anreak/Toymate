using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class ChatmessageDAO(MarketplaceDbContext dbContext)
    {
        public async Task<Chatmessage?> GetById(uint id)
        {
            return await dbContext.Chatmessages.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<int> Update(Chatmessage entity)
        {
            dbContext.Update(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Chatmessage entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Chatmessage entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
