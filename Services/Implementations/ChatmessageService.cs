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

        public BaseResponseDto GetByUserId(string userId)
        {
            var response = new BaseResponseDto();

            Guid id = Guid.Empty;
            if (string.IsNullOrEmpty(userId) && Guid.TryParse(userId, out id))
            {
                response.Result = ResultValue.Failed;
                response.Message = "SenderId is required";
                return response;
            }
            response.Data = _daoConversation.GetById(id).Select(a=>new ChatconversatiOutDto
            {
                CreatedAt = a.CreatedAt,
                Id = a.Id,
                LastUpdated = a.LastUpdated,
                User1Id = a.User1Id,
                User2Id = a.User2Id
            });
            response.Result = response.Data == null ? ResultValue.NoData : ResultValue.Success;
            return response;
        }
        public async Task<BaseResponseDto> Initialize(ChatconversationInsertDto entity,string userId)
        {
            var baseResponseDto = new BaseResponseDto();
            try
            {
                Guid uid = Guid.Empty;
                if (string.IsNullOrEmpty(userId) && Guid.TryParse(userId, out uid))
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "UserId is required";
                    return baseResponseDto;
                }
                if (uid == entity.UserId)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "Cannot create conversation with yourself";
                    return baseResponseDto;
                }
                if(await _daoConversation.GetConversationBetweenUsers(uid, entity.UserId) != null)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "Conversation between these users already exists";
                    return baseResponseDto;
                }

                var product = new Chatconversation()
                {
                    CreatedAt = DateTime.Now,
                    User1Id = uid,
                    User2Id = entity.UserId,
                    LastUpdated = DateTime.Now
                };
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
        public async Task<BaseResponseDto> SendMessage(ChatmessageInsertDto entity, string senderId)
        {
            var baseResponseDto = new BaseResponseDto();
            var product = AutoMapperConfig.Mapper.Map<Chatmessage>(entity);
            try
            {
                Guid id = Guid.Empty;
                if (string.IsNullOrEmpty(senderId) && Guid.TryParse(senderId, out id))
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "SenderId is required";
                    return baseResponseDto;
                }
                var conversa =await _daoConversation.GetById(product.ConversationId);
                if (conversa != null)
                {
                    conversa.LastUpdated = DateTime.Now;
                    await _daoConversation.Update(conversa);
                    product.SentAt = DateTime.Now;
                    product.SenderId = id;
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

        public async Task<BaseResponseDto> Delete(uint id, string userId)
        {
            var response = new BaseResponseDto();
            try
            {
                Guid uid = Guid.Empty;
                if (string.IsNullOrEmpty(userId) && Guid.TryParse(userId, out uid))
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "SenderId is required";
                    return response;
                }
                var entity = await _daoConversation.GetById(id);
                if (entity.User1Id != uid && entity.User2Id != uid)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "You are not part of this conversation";
                    return response;
                }
                if (entity == null)
                {
                    response.Result = ResultValue.NoData;
                    return response;
                }
                response.Result = await _daoConversation.Delete(entity) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            }catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }
            return response;
        }
    }
}
