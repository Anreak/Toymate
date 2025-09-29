using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.RefundDtos;

namespace Services.Interfaces
{
    public interface IRefundService
    {
        IQueryable<Refund> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(RefundInsertDto entity);
        Task<BaseResponseDto> Update(RefundUpdateDto entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
