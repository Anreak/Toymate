using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class RoleDao(MarketplaceDbContext dbContext)
    {
        public IQueryable<Role> GetAllRoles()
        {
            return dbContext.Roles;
        }

        public async Task<Role?> GetRoleById(uint id)
        {
            return await dbContext.Roles.FirstOrDefaultAsync(u => u.Id == id);
        }
        public async Task<Role?> GetRoleByName(string name)
        {
            return await dbContext.Roles.FirstOrDefaultAsync(u => u.Name == name);
        }

        public async Task AddRole(Role Role)
        {
            await dbContext.Roles.AddAsync(Role);
            await dbContext.SaveChangesAsync();
        }

        public async Task UpdateRole(Role Role)
        {
            dbContext.Roles.Update(Role);
            await dbContext.SaveChangesAsync();
        }

        public async Task DeleteRole(Role Role)
        {
            dbContext.Roles.Remove(Role);
            await dbContext.SaveChangesAsync();
        }
    }
}
