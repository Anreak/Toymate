using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface IPayoutService
    {
        IQueryable<Payout> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(Payout entity);
        Task<BaseResponseDto> Update(Payout entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
