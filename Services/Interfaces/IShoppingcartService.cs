using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.ShoppingcartDtos;

namespace Services.Interfaces
{
    public interface IShoppingcartService
    {
        IQueryable<Shoppingcart> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(ShoppingcartInsertDto entity);
        Task<BaseResponseDto> Update(ShoppingcartUpdateDto entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
