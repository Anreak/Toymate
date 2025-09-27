using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface IRefundService
    {
        IQueryable<Refund> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(Refund entity);
        Task<BaseResponseDto> Update(Refund entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
