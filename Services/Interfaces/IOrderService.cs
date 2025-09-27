using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface IOrderService
    {
        IQueryable<Order> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(Order entity);
        Task<BaseResponseDto> Update(Order entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
