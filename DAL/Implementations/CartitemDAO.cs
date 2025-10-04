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

        public async Task<Cartitem?> GetCartById(uint cartId)
        {
            return await dbContext.Cartitems.FirstOrDefaultAsync(cart => cart.Id == cartId);
        }

        public async Task<int> UpdateCart(Cartitem cartitem)
        {
            dbContext.Attach(cartitem);
            dbContext.Entry(cartitem).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> InsertCart(Cartitem cartitem)
        {
            dbContext.Add(cartitem);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> DeleteCart(Cartitem cartitem)
        {
            dbContext.Remove(cartitem);
            return await dbContext.SaveChangesAsync();
        }

    }
}
