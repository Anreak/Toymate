using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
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
            return _discountDAO.GetAllDiscounts().Select(a=>new Discount
            {
                EndDate = a.EndDate.AddHours(7),
                StartDate = a.StartDate.AddHours(7),
                Code = a.Code,
                CurrentUses = a.CurrentUses,
                Description = a.Description,
                DiscountType = a.DiscountType,
                Id = a.Id,
                IsActive = a.IsActive,
                MaximumUses = a.MaximumUses,
                MinimumOrderAmount = a.MinimumOrderAmount,
                Value = a.Value
            });
        }

        public async Task<BaseResponseDto> GetDiscountById(uint discountId)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                var item = await _discountDAO.GetDiscountById(discountId);
                item.StartDate.AddHours(7);
                item.EndDate.AddHours(7);
                baseResponseDto.Data = item;
                baseResponseDto.Result = baseResponseDto.Data == null ? ResultValue.NoData : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> GetDiscountByCode(string code)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                baseResponseDto.Data = await _discountDAO.GetDiscountByCode(code);
                baseResponseDto.Result = baseResponseDto.Data == null ? ResultValue.NoData : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> InsertDiscount(InsertDiscountInDto discountDto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            var discount = AutoMapperConfig.Mapper.Map<Discount>(discountDto);
            try
            {
                if (await _discountDAO.GetDiscountByCode(discountDto.Code) != null)
                {
                    baseResponseDto.Result = ResultValue.ModificationError;
                    baseResponseDto.Message = "Mã giảm giá đã tồn tại";
                    return baseResponseDto;
                }
                if (discountDto.StartDate > discountDto.EndDate)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "Ngày bắt đầu phải lớn hơn ngày kết thúc";
                    return baseResponseDto;
                }
                int affectedRow = await _discountDAO.InsertDiscount(discount);
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> UpdateDiscount(UpdateDiscountInDto discountDto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                var existingDiscount = await _discountDAO.GetDiscountById(discountDto.Id);

                if (await _discountDAO.GetDiscountByCode(discountDto.Code) != null && discountDto.Code!=existingDiscount.Code)
                {
                    baseResponseDto.Result = ResultValue.ModificationError;
                    baseResponseDto.Message = "Mã giảm giá đã tồn tại";
                    return baseResponseDto;
                }
                if (existingDiscount == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                }
                if (discountDto.StartDate > discountDto.EndDate)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "Ngày bắt đầu phải lớn hơn ngày kết thúc";
                    return baseResponseDto;
                }
                var discount = AutoMapperConfig.Mapper.Map(discountDto, existingDiscount);
                int affectedRow = await _discountDAO.UpdateDiscount(existingDiscount);
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (DbUpdateException ex)
            {
                baseResponseDto.Result = ResultValue.ModificationError;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> DeleteDiscount(uint discountId)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                var discount = await _discountDAO.GetDiscountById(discountId);
                if (discount != null)
                {
                    int affectedRow = await _discountDAO.DeleteDiscount(discount);
                    baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
                }
                else
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                }
            }
            catch (DbUpdateException ex)
            {
                baseResponseDto.Result = ResultValue.ModificationError;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }
    }
}


