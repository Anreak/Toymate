using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface ISupportticketService
    {
        IQueryable<Supportticket> GetAll();
        Task<BaseResponseDto> GetById(uint id);
        Task<BaseResponseDto> Insert(Supportticket entity);
        Task<BaseResponseDto> Update(Supportticket entity);
        Task<BaseResponseDto> Delete(uint id);
    }
}
