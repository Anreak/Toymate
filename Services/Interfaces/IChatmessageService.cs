using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.ChatmessageDtos;

namespace Services.Interfaces
{
    public interface IChatmessageService
    {
        BaseResponseDto GetByUserId(string id);
        Task<BaseResponseDto> Initialize(ChatconversationInsertDto entity, string userId);
        Task<BaseResponseDto> SendMessage(ChatmessageInsertDto entity, string userId);
        Task<BaseResponseDto> Update(ChatmessageUpdateDto entity);
        Task<BaseResponseDto> Delete(uint id, string userId);
    }
}
