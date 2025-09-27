using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface IBlacklistedentryService
    {
        IQueryable<Blacklistedentry> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(Blacklistedentry entity);
        Task<BaseResponseDto> Update(Blacklistedentry entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
