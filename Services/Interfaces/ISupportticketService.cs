using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.SupportticketDtos;

namespace Services.Interfaces
{
    public interface ISupportticketService
    {
        IQueryable<SupportTicketOutDto> GetAll(bool getProcessing = false, bool getCompleted = false);
        Task<BaseResponseDto> GetById(uint id);
        Task<BaseResponseDto> Insert(SupportTicketInDto entity, string userId);
        Task<BaseResponseDto> ProcessTicket(uint id);
        Task<BaseResponseDto> CompleteTicket(uint id);
        Task<BaseResponseDto> Delete(uint id);
    }
}
