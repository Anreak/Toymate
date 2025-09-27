using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface IChatmessageService
    {
        IQueryable<Chatmessage> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(Chatmessage entity);
        Task<BaseResponseDto> Update(Chatmessage entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
