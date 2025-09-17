using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Services.Utils;
using Shared.Dtos.DiscountDtos.InDto;

namespace Services.Implementations
{
    public class DiscountService : IDiscountService
    {
        private readonly DiscountDAO _discountDAO;

        public DiscountService(DiscountDAO discountDAO)
        {
            _discountDAO = discountDAO;
        }

        public IQueryable<Discount> GetAllDiscounts()
        {
            return _discountDAO.GetAllDiscounts();
        }

        public async Task<Discount?> GetDiscountById(int discountId)
        {
            return await _discountDAO.GetDiscountById(discountId);
        }

        public async Task<Discount?> GetDiscountByCode(string code)
        {
            return await _discountDAO.GetDiscountByCode(code);
        }

        public async Task InsertDiscount(InsertDiscountInDto discountDto)
        {
            var discount = AutoMapperConfig.Mapper.Map<Discount>(discountDto);
            await _discountDAO.InsertDiscount(discount);
        }

        public async Task UpdateDiscount(UpdateDiscountInDto discountDto)
        {
            var discount = AutoMapperConfig.Mapper.Map<Discount>(discountDto);
            await _discountDAO.UpdateDiscount(discount);
        }

        public async Task DeleteDiscount(int discountId)
        {
            var discount = await _discountDAO.GetDiscountById(discountId);
            if (discount != null)
            {
                await _discountDAO.DeleteDiscount(discount);
            }
        }
    }
}


