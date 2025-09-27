using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface IOrderitemService
    {
        IQueryable<Orderitem> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(Orderitem entity);
        Task<BaseResponseDto> Update(Orderitem entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
