using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.InternalbankdepositDtos;

namespace Services.Implementations
{
    public class InternalbankdepositService : IInternalbankdepositService
    {
        private readonly InternalbankdepositDAO _dao;

        public InternalbankdepositService(InternalbankdepositDAO dao)
        {
            _dao = dao;
        }

        public IQueryable<Internalbankdeposit> GetAll()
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

        public async Task<BaseResponseDto> Insert(InternalbankdepositInsertDto entity)
        {
            var response = new BaseResponseDto();
            var product = AutoMapperConfig.Mapper.Map<Internalbankdeposit>(entity);

            response.Result = await _dao.Insert(product) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            return response;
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
