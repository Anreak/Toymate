using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.BlacklistedentryDtos;

namespace Services.Interfaces
{
    public interface IBlacklistedentryService
    {
        IQueryable<Blacklistedentry> GetAll();
        Task<BaseResponseDto> GetById(uint id);
        Task<BaseResponseDto> Insert(BlacklistedentryInsertDto entity);
        Task<BaseResponseDto> Update(BlacklistedentryUpdateDto entity);
        Task<BaseResponseDto> Delete(uint id);
    }
}
