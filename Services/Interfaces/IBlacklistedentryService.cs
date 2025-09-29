using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.BlacklistedentryDtos;

namespace Services.Interfaces
{
    public interface IBlacklistedentryService
    {
        IQueryable<Blacklistedentry> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(BlacklistedentryInsertDto entity);
        Task<BaseResponseDto> Update(BlacklistedentryUpdateDto entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
