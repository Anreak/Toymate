using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.SellerFinancialDtos.InDto;

namespace Services.Interfaces
{
    public interface ISellerFinancialService
    {
        IQueryable<Sellerfinancial> GetAllSellerFinancials();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> GetBySellerId(int sellerId);
        Task<BaseResponseDto> Insert(InsertSellerFinancialInDto sf);
        Task<BaseResponseDto> Update(UpdateSellerFinancialInDto sf);
        Task<BaseResponseDto> Delete(int id);
    }
}


