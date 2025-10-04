using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.CustomerpaymentDtos;

namespace Services.Implementations
{
    public class CustomerpaymentService : ICustomerpaymentService
    {
        private readonly CustomerpaymentDAO _dao;

        public CustomerpaymentService(CustomerpaymentDAO dao)
        {
            _dao = dao;
        }

        public IQueryable<Customerpayment> GetAll()
        {
            return _dao.GetAll();
        }

        public async Task<BaseResponseDto> GetById(uint id)
        {
            var response = new BaseResponseDto();
            response.Data = await _dao.GetById(id);
            response.Result = response.Data == null ? ResultValue.NoData : ResultValue.Success;
            return response;
        }
        //TODO
        public async Task<BaseResponseDto> Insert(CustomerpaymentInsertDto entity)
        {
            //var response = new BaseResponseDto();
            //response.Result = await _dao.Insert(entity) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            return null;
        }

        public async Task<BaseResponseDto> Update(CustomerpaymentService entity)
        {
            //    var response = new BaseResponseDto();
            //    response.Result = await _dao.Update(entity) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            return null;
        }

        public async Task<BaseResponseDto> Delete(uint id)
        {
            var response = new BaseResponseDto();
            var entity = await _dao.GetById(id);
            if (entity == null)
            {
                response.Result = ResultValue.NoData;
                return response;
            }
            response.Result = await _dao.Delete(entity) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            return response;
        }
    }
}
