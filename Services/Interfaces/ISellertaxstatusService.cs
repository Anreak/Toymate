using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface ISellertaxstatusService
    {
        IQueryable<Sellertaxstatus> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(Sellertaxstatus entity);
        Task<BaseResponseDto> Update(Sellertaxstatus entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
