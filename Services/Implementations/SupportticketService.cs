using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.SupportticketDtos;

namespace Services.Implementations
{
    public class SupportticketService : ISupportticketService
    {
        private readonly SupportticketDAO _dao;

        public SupportticketService(SupportticketDAO dao)
        {
            _dao = dao;
        }


        public async Task<BaseResponseDto> GetById(uint id)
        {
            var response = new BaseResponseDto();
            try
            {
                var res = await _dao.GetById(id);
                response.Result = res == null ? ResultValue.NoData : ResultValue.Success;
                response.Data = new SupportTicketOutDto()
                {
                    Id = res.Id,
                    Subject = res.Subject,
                    Description = res.Description,
                    CreatedAt = res.CreatedAt,
                    Status = res.Status,
                    UserId = res.UserId,
                    ClosedAt = res.ClosedAt,
                    UserName = res.User != null ? res.User.UserName : "Không có tên"
                };
            }
            catch (Exception)
            {
                response.Result = ResultValue.Failed;
                return response;
            }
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

        public IQueryable<SupportTicketOutDto> GetAll(bool getProcessing = false, bool getCompleted = false)
        {
            var query = _dao.GetAll();
            if (!getProcessing && !getCompleted)
            {
                query = query.Where(t => t.Status == SupportTicketStatus.Open);
            }
            else if (!getCompleted)
            {
                query = query.Where(t => t.Status != SupportTicketStatus.Closed);
            }
            else
            {
                query = query.Where(t => t.Status != SupportTicketStatus.InProgress);
            }
            return query.Select(res => new SupportTicketOutDto()
            {
                Id = res.Id,
                Subject = res.Subject,
                Description = res.Description,
                CreatedAt = res.CreatedAt,
                Status = res.Status,
                UserId = res.UserId,
                ClosedAt = res.ClosedAt,
                UserName = res.User != null ? res.User.UserName : "Không có tên"
            });
        }

        public async Task<BaseResponseDto> Insert(SupportTicketInDto entity, string userId)
        {
            var response = new BaseResponseDto();
            try
            {
                if (entity == null)
                {
                    response.Result = ResultValue.NoData;
                    return response;
                }
                if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid guid))
                {
                    response.Result = ResultValue.Failed;
                    return response;
                }
                var res = new Supportticket()
                {
                    CreatedAt = DateTime.UtcNow,
                    Description = entity.Description,
                    Subject = entity.Subject,
                    Status = SupportTicketStatus.Open,
                    UserId = guid
                };
                response.Result = await _dao.Insert(res) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                response.Message = ErrorMessage.ServerError;
                return response;
            }
            return response;
        }

        public async Task<BaseResponseDto> ProcessTicket(uint id)
        {
            var response = new BaseResponseDto();
            try
            {
                var item = await _dao.GetById(id);
                if (item == null)
                {
                    response.Result = ResultValue.NoData;
                    return response;
                }
                item.Status = SupportTicketStatus.InProgress;
                var res = await _dao.Update(item);
                response.Result = res > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                return response;
            }
            return response;
        }

        public async Task<BaseResponseDto> CompleteTicket(uint id)
        {
            var response = new BaseResponseDto();
            try
            {
                var item = await _dao.GetById(id);
                if (item == null)
                {
                    response.Result = ResultValue.NoData;
                    return response;
                }
                item.Status = SupportTicketStatus.Closed;
                item.ClosedAt = DateTime.UtcNow;
                var res = await _dao.Update(item);
                response.Result = res > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            }
            catch (Exception ex)
            {
                response.Result = ResultValue.Failed;
                return response;
            }
            return response;
        }
    }
}
