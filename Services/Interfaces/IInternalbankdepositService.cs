using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface IInternalbankdepositService
    {
        IQueryable<Internalbankdeposit> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(Internalbankdeposit entity);
        Task<BaseResponseDto> Update(Internalbankdeposit entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
