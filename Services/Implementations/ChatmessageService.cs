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
        private readonly ChatconversationDAO _daoConversation;

        public ChatmessageService(ChatmessageDAO dao, ChatconversationDAO daoConversation)
        {
            _dao = dao;
            _daoConversation = daoConversation;
        }

        public IQueryable<Chatmessage> GetAll()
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
        public async Task<BaseResponseDto> Initialize(ChatconversationInsertDto entity)
        {
            var baseResponseDto = new BaseResponseDto();
            var product = AutoMapperConfig.Mapper.Map<Chatconversation>(entity);
            try
            {
                product.CreatedAt = DateTime.Now;
                product.LastUpdated = DateTime.Now;
                int affectedRow = await _daoConversation.Insert(product);
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }
        public async Task<BaseResponseDto> Insert(ChatmessageInsertDto entity)
        {
            var baseResponseDto = new BaseResponseDto();
            var product = AutoMapperConfig.Mapper.Map<Chatmessage>(entity);
            try
            {
                var conversa =await _daoConversation.GetById(product.ConversationId);
                if (conversa != null)
                {
                    conversa.LastUpdated = DateTime.Now;
                    await _daoConversation.Update(conversa);
                    product.SentAt = DateTime.Now;
                    int affectedRow = await _dao.Insert(product);
                    baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
                }
                else
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                }
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> Update(ChatmessageUpdateDto entity)
        {
            var baseResponseDto = new BaseResponseDto();
            var product = AutoMapperConfig.Mapper.Map<Chatmessage>(entity);
            try
            {
                var conversa = await _daoConversation.GetById(product.ConversationId);
                if (conversa != null)
                {
                    var existing = await _dao.GetById(product.Id);
                    if (existing != null)
                    {
                        conversa.LastUpdated = DateTime.Now;
                        await _daoConversation.Update(conversa);
                        product.SentAt = DateTime.Now;
                        product.SentAt = existing.SentAt;
                        int affectedRow = await _dao.Update(product);
                        baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
                    }
                }
                else
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                }
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> Delete(uint id)
        {
            var response = new BaseResponseDto();
            var entity = await _daoConversation.GetById(id);
            if (entity == null)
            {
                response.Result = ResultValue.NoData;
                return response;
            }
            response.Result = await _daoConversation.Delete(entity) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            return response;
        }
    }
}
