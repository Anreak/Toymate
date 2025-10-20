using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.InsertTransactionDtos;
using Shared.Dtos.TransactionDtos;

namespace Services.Implementations
{
    public class TransactionService : ITransactionService
    {
        private readonly TransactionDAO _dao;

        public TransactionService(TransactionDAO dao)
        {
            _dao = dao;
        }

        public IQueryable<Transaction> GetAll()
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

        public async Task<BaseResponseDto> Insert(TransactionInsertDto entity)
        {
            var response = new BaseResponseDto();
            var product = AutoMapperConfig.Mapper.Map<Transaction>(entity);

            response.Result = await _dao.Insert(product) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            return response;
        }

        public async Task<BaseResponseDto> Update(TransactionUpdateDto entity)
        {
            var response = new BaseResponseDto();

            var existingEntity = await _dao.GetById(entity.Id); 
            if(existingEntity == null)
            {
                response.Result = ResultValue.NoData;
                return response;
            }
            AutoMapperConfig.Mapper.Map(entity,existingEntity);


            response.Result = await _dao.Update(existingEntity) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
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
