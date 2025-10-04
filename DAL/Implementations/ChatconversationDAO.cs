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

        public async Task<Chatconversation?> GetById(uint id)
        {
            return await dbContext.Chatconversations.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<int> Update(Chatconversation entity)
        {
            dbContext.Attach(entity);
            dbContext.Entry(entity).State = EntityState.Modified;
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
