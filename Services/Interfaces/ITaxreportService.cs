using DAL.Models;
using Shared.Dtos;

namespace Services.Interfaces
{
    public interface ITaxreportService
    {
        IQueryable<Taxreport> GetAll();
        Task<BaseResponseDto> GetById(int id);
        Task<BaseResponseDto> Insert(Taxreport entity);
        Task<BaseResponseDto> Update(Taxreport entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
