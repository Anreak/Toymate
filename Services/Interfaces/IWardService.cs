using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface IWardService
    {
        IQueryable<Ward> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(Ward entity);
        Task<BaseResponseDto> Update(Ward entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
