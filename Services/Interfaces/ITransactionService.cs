using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface ITransactionService
    {
        IQueryable<Transaction> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(Transaction entity);
        Task<BaseResponseDto> Update(Transaction entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
