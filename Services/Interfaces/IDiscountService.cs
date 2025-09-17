using DAL.Models;
using Shared.Dtos.DiscountDtos.InDto;

namespace Services.Interfaces
{
    public interface IDiscountService
    {
        IQueryable<Discount> GetAllDiscounts();
        Task<Discount?> GetDiscountById(int discountId);
        Task<Discount?> GetDiscountByCode(string code);
        Task InsertDiscount(InsertDiscountInDto discount);
        Task UpdateDiscount(UpdateDiscountInDto discount);
        Task DeleteDiscount(int discountId);
    }
}


