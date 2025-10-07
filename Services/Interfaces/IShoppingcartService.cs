using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.ShoppingcartDtos;

namespace Services.Interfaces
{
    public interface IShoppingcartService
    {
        Task<BaseResponseDto> GetByUserId(Guid sellerId);
        Task<BaseResponseDto> Insert(ShoppingcartInsertDto entity, Guid sellerId);
        Task<BaseResponseDto> Update(ShoppingcartUpdateDto entity, Guid sellerId);
        Task<BaseResponseDto> Delete(Guid sellerId);
    }
}
