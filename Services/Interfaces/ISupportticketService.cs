using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface ISupportticketService
    {
        IQueryable<Supportticket> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(Supportticket entity);
        Task<BaseResponseDto> Update(Supportticket entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
