using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.ChatmessageDtos;

namespace Services.Implementations
{
    public class ChatmessageService : IChatmessageService
    {
        private readonly ChatmessageDAO _dao;

        public ChatmessageService(ChatmessageDAO dao)
        {
            _dao = dao;
        }

        public IQueryable<Chatmessage> GetAll()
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

        public async Task<BaseResponseDto> Insert(ChatmessageInsertDto entity)
        {
            var response = new BaseResponseDto();
            var product = AutoMapperConfig.Mapper.Map<Chatmessage>(entity);
            response.Result = await _dao.Insert(product) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            return response;
        }

        public async Task<BaseResponseDto> Update(ChatmessageUpdateDto entity)
        {
            var response = new BaseResponseDto();
            var product = AutoMapperConfig.Mapper.Map<Chatmessage>(entity);

            response.Result = await _dao.Update(product) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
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
