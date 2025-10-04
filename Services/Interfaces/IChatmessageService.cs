using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.ChatmessageDtos;

namespace Services.Interfaces
{
    public interface IChatmessageService
    {
        IQueryable<Chatmessage> GetAll();
        Task<BaseResponseDto> GetById(uint id);
        Task<BaseResponseDto> Insert(ChatmessageInsertDto entity);
        Task<BaseResponseDto> Update(ChatmessageUpdateDto entity);
        Task<BaseResponseDto> Delete(uint id);
    }
}
