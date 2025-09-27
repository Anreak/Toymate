using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface ISellerdetailService
    {
        IQueryable<Sellerdetail> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(Sellerdetail entity);
        Task<BaseResponseDto> Update(Sellerdetail entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
