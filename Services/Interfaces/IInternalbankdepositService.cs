using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.InternalbankdepositDtos;

namespace Services.Interfaces
{
    public interface IInternalbankdepositService
    {
        IQueryable<Internalbankdeposit> GetAll();
        Task<BaseResponseDto> GetById(uint id);
        Task<BaseResponseDto> Insert(InternalbankdepositInsertDto entity);
        Task<BaseResponseDto> Delete(uint id);
    }
}
