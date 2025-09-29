using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.PayoutDtos;

namespace Services.Interfaces
{
    public interface IPayoutService
    {
        IQueryable<Payout> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(PayoutInsertDto entity);
        Task<BaseResponseDto> Update(PayoutUpdateDto entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
