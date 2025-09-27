using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface IDistrictService
    {
        IQueryable<District> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(District entity);
        Task<BaseResponseDto> Update(District entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
