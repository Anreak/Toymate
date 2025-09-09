using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Implementations
{
    public class CartitemDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Cartitem> GetAllCart()
        {
            return dbContext.Cartitems;
        }

        public async Task<Cartitem?> GetCartById(int cartId)
        {
            return await dbContext.Cartitems.FirstOrDefaultAsync(cart => cart.Id == cartId);
        }

        public async Task UpdateCart(Cartitem cartitem)
        {
            dbContext.Attach(cartitem);
            dbContext.Entry(cartitem).State = EntityState.Modified;
            await dbContext.SaveChangesAsync();
        }

        public async Task InsertCart(Cartitem cartitem)
        {
            dbContext.Add(cartitem);
            await dbContext.SaveChangesAsync();
        }

        public async Task DeleteCart(Cartitem cartitem)
        {
            dbContext.Remove(cartitem);
            await dbContext.SaveChangesAsync();
        }

    }
}
