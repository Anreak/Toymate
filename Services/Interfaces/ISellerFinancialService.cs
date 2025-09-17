using DAL.Models;
using Shared.Dtos.SellerFinancialDtos.InDto;

namespace Services.Interfaces
{
    public interface ISellerFinancialService
    {
        IQueryable<Sellerfinancial> GetAllSellerFinancials();
        Task<Sellerfinancial?> GetById(int id);
        Task<Sellerfinancial?> GetBySellerId(int sellerId);
        Task Insert(InsertSellerFinancialInDto sf);
        Task Update(UpdateSellerFinancialInDto sf);
        Task Delete(int id);
    }
}


