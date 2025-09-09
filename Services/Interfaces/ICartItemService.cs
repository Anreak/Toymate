using DAL.Models;
using Shared.Dtos.CartItemDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface ICartItemService
    {
        IQueryable<Cartitem> GetAllCart();
        Task<Cartitem?> GetCartById(int cartId);
        Task UpdateCart(UpdateCartInDto cartitem);
        Task InsertCart(InsertCartInDto cartitem);
        Task DeleteCart(int cartId);
    }
}
