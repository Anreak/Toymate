using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Services.Utils;
using Shared.Dtos.CartItemDtos;

namespace Services.Implementations
{
    public class CartItemService : ICartItemService
    {
        private readonly CartitemDAO _cartitemDAO;

        public CartItemService(CartitemDAO cartitemDAO)
        {
            _cartitemDAO = cartitemDAO;
        }

        public IQueryable<Cartitem> GetAllCart()
        {
            return _cartitemDAO.GetAllCart();
        }

        public async Task<Cartitem?> GetCartById(int cartId)
        {
            return await _cartitemDAO.GetCartById(cartId);
        }

        public async Task UpdateCart(UpdateCartInDto cartitemDto)
        {
            var cartitem = AutoMapperConfig.Mapper.Map<Cartitem>(cartitemDto);
            await _cartitemDAO.UpdateCart(cartitem);
        }

        public async Task InsertCart(InsertCartInDto cartitemDto)
        {
            var cartitem = AutoMapperConfig.Mapper.Map<Cartitem>(cartitemDto);
            cartitem.AddedAt = DateTime.UtcNow;
            await _cartitemDAO.InsertCart(cartitem);
        }

        public async Task DeleteCart(int cartId)
        {
            var cartitem = await _cartitemDAO.GetCartById(cartId);
            if (cartitem != null)
            {
                await _cartitemDAO.DeleteCart(cartitem);
            }
        }
    }
}
