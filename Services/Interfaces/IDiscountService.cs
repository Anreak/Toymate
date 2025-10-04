using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.DiscountDtos.InDto;

namespace Services.Interfaces
{
    public interface IDiscountService
    {
        IQueryable<Discount> GetAllDiscounts();
        Task<BaseResponseDto> GetDiscountById(uint discountId);
        Task<BaseResponseDto> GetDiscountByCode(string code);
        Task<BaseResponseDto> InsertDiscount(InsertDiscountInDto discount);
        Task<BaseResponseDto> UpdateDiscount(UpdateDiscountInDto discount);
        Task<BaseResponseDto> DeleteDiscount(uint discountId);
    }
}


