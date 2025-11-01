using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.ChatmessageDtos;
using System.Threading.Tasks;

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
            if (!string.IsNullOrEmpty(userId) && !Guid.TryParse(userId, out id))
            {
                response.Result = ResultValue.Failed;
                response.Message = "Không tìm thấy người gửi";
                return response;
            }
            response.Data = _daoConversation.GetById(id).Select(a => new ChatconversatiOutDto
            {
                CreatedAt = a.CreatedAt,
                Id = a.Id,
                LastUpdated = a.LastUpdated,
                User1Id = a.User1Id,
                User2Id = a.User2Id,
                User1Name = a.User1.Seller != null ? a.User1.Seller.ShopName : a.User1.UserName,
                User2Name = a.User2.Seller != null ? a.User2.Seller.ShopName : a.User2.UserName,
            });
            response.Result = response.Data == null ? ResultValue.NoData : ResultValue.Success;
            return response;
        }


        public async Task<BaseResponseDto> GetChatMessages(Guid receiverId, string userId)
        {
            var response = new BaseResponseDto();
            Guid id = Guid.Empty;
            if (!string.IsNullOrEmpty(userId) && !Guid.TryParse(userId, out id))
            {
                response.Result = ResultValue.Failed;
                response.Message = "Không tìm thấy người gửi";
                return response;
            }
            var chatConversa = (await _daoConversation.GetConversationBetweenUsers(id, receiverId));
            if (chatConversa == null)
            {
                response.Result = ResultValue.NoData;
                return response;
            }

            response.Data = chatConversa.Chatmessages.Select(
            a => new ChatMessageOutDto
            {
                Id = a.Id,
                SenderId = a.SenderId,
                Message = a.Message,
                SentAt = a.SentAt
            });
            response.Result = response.Data == null ? ResultValue.NoData : ResultValue.Success;
            return response;
        }

        private async Task<BaseResponseDto> Initialize(ChatmessageInsertDto entity, Guid uid)
        {
            var baseResponseDto = new BaseResponseDto();
            try
            {
                if (uid == entity.UserId)
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "Không thể nhắn tin với chính mình";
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
            try
            {
                Guid id = Guid.Empty;
                if (!string.IsNullOrEmpty(senderId) && !Guid.TryParse(senderId, out id))
                {
                    baseResponseDto.Result = ResultValue.Failed;
                    baseResponseDto.Message = "Không tìm thấy người gửi ";
                    return baseResponseDto;
                }
                var conversation = await _daoConversation.GetConversationBetweenUsers(id, entity.UserId);
                if (conversation == null)
                {
                    baseResponseDto = await Initialize(entity, id);
                    if (baseResponseDto.Result != ResultValue.Success)
                    {
                        return baseResponseDto;
                    }
                }
                var conversa = await _daoConversation.GetConversationBetweenUsers(id, entity.UserId);
                if (conversa != null)
                {
                    conversa.LastUpdated = DateTime.Now;
                    await _daoConversation.Update(conversa);
                    var message = new Chatmessage()
                    {
                        ConversationId = conversa.Id,
                        Message = entity.Message,
                        SenderId = id,
                        SentAt = DateTime.Now,
                    };
                    int affectedRow = await _dao.Insert(message);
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
            try
            {
                var conversa = await _daoConversation.GetById(entity.ConversationId);
                if (conversa != null)
                {
                    var existing = await _dao.GetById(entity.Id);
                    if (existing != null)
                    {
                        conversa.LastUpdated = DateTime.Now;
                        await _daoConversation.Update(conversa);
                        AutoMapperConfig.Mapper.Map(entity, existing);
                        existing.SentAt = DateTime.Now;
                        existing.SentAt = existing.SentAt;
                        int affectedRow = await _dao.Update(existing);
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
                if (!string.IsNullOrEmpty(userId) && !Guid.TryParse(userId, out uid))
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Không tìm thấy người gửi";
                    return response;
                }
                var entity = await _daoConversation.GetById(id);
                if (entity.User1Id != uid && entity.User2Id != uid)
                {
                    response.Result = ResultValue.Failed;
                    response.Message = "Bạn không phải 1 phần của nhóm chat này";
                    return response;
                }
                if (entity == null)
                {
                    response.Result = ResultValue.NoData;
                    return response;
                }
                response.Result = await _daoConversation.Delete(entity) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
            }
            return response;
        }
    }
}
