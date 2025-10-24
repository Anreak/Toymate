using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.RefundDtos;
using Shared.Dtos.RefundDtos.OutDto;

namespace Services.Interfaces
{
    public interface IRefundService
    {
        IQueryable<RefundViewOutDto> GetAll();
        Task<BaseResponseDto> GetById(uint id);
        Task<BaseResponseDto> Insert(RefundInsertDto entity);
        Task<BaseResponseDto> Update(RefundUpdateDto entity);
        Task<BaseResponseDto> Delete(uint id);
    }
}
