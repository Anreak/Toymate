using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface IChatconversationService
    {
        IQueryable<Chatconversation> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(Chatconversation entity);
        Task<BaseResponseDto> Update(Chatconversation entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
