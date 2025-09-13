using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.CartItemInDtos.InDto;

namespace Services.Interfaces
{
    public interface ICartItemService
    {
        IQueryable<Cartitem> GetAllCart();
        Task<BaseResponseDto> GetCartById(int cartId);
        Task<BaseResponseDto> UpdateCart(UpdateCartInDto cartitem);
        Task<BaseResponseDto> InsertCart(InsertCartInDto cartitem);
        Task<BaseResponseDto> DeleteCart(int cartId);
    }
}
