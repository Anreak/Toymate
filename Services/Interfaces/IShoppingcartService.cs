using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface IShoppingcartService
    {
        IQueryable<Shoppingcart> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(Shoppingcart entity);
        Task<BaseResponseDto> Update(Shoppingcart entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
