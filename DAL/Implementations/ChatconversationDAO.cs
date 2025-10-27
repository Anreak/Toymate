using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class ChatconversationDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Chatconversation> GetAll()
        {
            return dbContext.Chatconversations;
        }

        public async Task<Chatconversation?> GetById(uint id, bool getMessages = false)
        {
            if (getMessages)
            {
                return await dbContext.Chatconversations.Include(a=>a.Chatmessages).FirstOrDefaultAsync(e => e.Id == id);

            }
            return await dbContext.Chatconversations.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Chatconversation?> GetConversationBetweenUsers(Guid id1, Guid id2)
        {
            return await dbContext.Chatconversations.Include(a => a.Chatmessages).FirstOrDefaultAsync(
                e => (e.User1Id == id1 && e.User2Id == id2) || (e.User1Id == id2 && e.User2Id == id1));
        }

        public IQueryable<Chatconversation> GetById(Guid id)
        {
            return dbContext.Chatconversations.Where(e => e.User1Id == id || e.User2Id == id)
                .Include(a=>a.User1).ThenInclude(a=>a.Seller).ThenInclude(a=>a.Sellerdetail)
                .Include(a=>a.User2).ThenInclude(a => a.Seller).ThenInclude(a => a.Sellerdetail);
        }

        public async Task<int> Update(Chatconversation entity)
        {
            dbContext.Update(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Insert(Chatconversation entity)
        {
            dbContext.Add(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> Delete(Chatconversation entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }
    }
}
