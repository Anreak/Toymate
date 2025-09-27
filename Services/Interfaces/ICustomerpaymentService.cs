using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface ICustomerpaymentService
    {
        IQueryable<Customerpayment> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(Customerpayment entity);
        Task<BaseResponseDto> Update(Customerpayment entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
