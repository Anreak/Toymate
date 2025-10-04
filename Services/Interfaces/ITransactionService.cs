using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.InsertTransactionDtos;
using Shared.Dtos.TransactionDtos;

namespace Services.Interfaces
{
    public interface ITransactionService
    {
        IQueryable<Transaction> GetAll();
        Task<BaseResponseDto> GetById(uint id);
        Task<BaseResponseDto> Insert(TransactionInsertDto entity);
        Task<BaseResponseDto> Update(TransactionUpdateDto entity);
        Task<BaseResponseDto> Delete(uint id);
    }
}
