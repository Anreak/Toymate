using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.CustomerpaymentDtos;

namespace Services.Interfaces
{
    public interface ICustomerpaymentService
    {
        IQueryable<Customerpayment> GetAll();
        Task<BaseResponseDto> GetById(int id);
        //TODO
        //Task<BaseResponseDto> Insert(CustomerpaymentInsertDto entity);
        //Task<BaseResponseDto> Update(CustomerpaymentUpdateDto entity);
        Task<BaseResponseDto> Delete(int id);
    }
}
