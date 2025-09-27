using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface IProvinceService
    {
        IQueryable<Province> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(Province entity);
        Task<BaseResponseDto> Update(Province entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
