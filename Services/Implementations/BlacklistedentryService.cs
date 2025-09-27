using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Shared.Constants;
using Shared.Dtos;

namespace Services.Implementations
{
    public class BlacklistedentryService : IBlacklistedentryService
    {
        private readonly BlacklistedentryDAO _dao;

        public BlacklistedentryService(BlacklistedentryDAO dao)
        {
            _dao = dao;
        }

        public IQueryable<Blacklistedentry> GetAll()
        {
            return _dao.GetAll();
        }

        public async Task<BaseResponseDto> GetById(int id)
        {
            var response = new BaseResponseDto();
            response.Data = await _dao.GetById(id);
            response.Result = response.Data == null ? ResultValue.NoData : ResultValue.Success;
            return response;
        }

        public async Task<BaseResponseDto> Insert(Blacklistedentry entity)
        {
            var response = new BaseResponseDto();
            response.Result = await _dao.Insert(entity) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            return response;
        }

        public async Task<BaseResponseDto> Update(Blacklistedentry entity)
        {
            var response = new BaseResponseDto();
            response.Result = await _dao.Update(entity) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            return response;
        }

        public async Task<BaseResponseDto> Delete(int id)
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
