using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.RefundDtos;

namespace Services.Implementations
{
    public class RefundService : IRefundService
    {
        private readonly RefundDAO _dao;
        private readonly MarketplaceDbContext _db;

        public RefundService(RefundDAO dao, MarketplaceDbContext db)
        {
            _dao = dao;
            _db = db;
        }

        public IQueryable<Refund> GetAll()
        {
            return _dao.GetAll()
                       .OrderByDescending(r => r.RequestDate)
                       .AsNoTracking();
        }

        public async Task<BaseResponseDto> GetById(uint id)
        {
            var response = new BaseResponseDto();
            response.Data = await _dao.GetById(id);
            response.Result = response.Data == null ? ResultValue.NoData : ResultValue.Success;
            return response;
        }

        public async Task<BaseResponseDto> Insert(RefundInsertDto dto)
        {
            var res = new BaseResponseDto();

            try
            {
                var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == dto.OrderId && o.UserId == dto.UserId);
                if (order == null)
                {
                    res.Result = ResultValue.Failed;
                    res.Message = "Không tìm thấy đơn hàng của bạn";
                    return res;
                }

                if (dto.Amount <= 0 || dto.Amount > order.FinalAmount)
                {
                    res.Result = ResultValue.Failed;
                    res.Message = "Số tiền hoàn không hợp lệ";
                    return res;
                }

                bool hasPending = await _db.Refunds.AnyAsync(r => r.OrderId == dto.OrderId && r.Status == "Pending");
                if (hasPending)
                {
                    res.Result = ResultValue.ModificationError;
                    res.Message = "Đã có yêu cầu hoàn tiền đang chờ xử lý";
                    return res;
                }

                var entity = new Refund
                {
                    OrderId = (uint)dto.OrderId,
                    UserId = dto.UserId,
                    Amount = dto.Amount,
                    Reason = dto.Reason ?? string.Empty,
                    Status = "Pending",
                    RequestDate = DateTime.UtcNow,
                    CompletionDate = null,
                    RefundTransactionId = null
                };

                res.Result = await _dao.Insert(entity) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
                res.Data = entity;
                return res;
            }
            catch
            {
                res.Result = ResultValue.Failed;
                res.Message = ErrorMessage.ServerError;
                return res;
            }
        }

        public async Task<BaseResponseDto> Update(RefundUpdateDto dto)
        {
            var res = new BaseResponseDto();
            try
            {
                var r = await _dao.GetById(dto.Id);
                if (r == null)
                {
                    res.Result = ResultValue.NoData;
                    return res;
                }

                switch (dto.Status)
                {
                    case "Approved":
                        if (r.Status != "Pending")
                        {
                            res.Result = ResultValue.ModificationError;
                            res.Message = "Chỉ duyệt refund đang Pending";
                            return res;
                        }
                        r.Status = "Approved";
                        break;

                    case "Rejected":
                        if (r.Status != "Pending")
                        {
                            res.Result = ResultValue.ModificationError;
                            res.Message = "Chỉ từ chối refund đang Pending";
                            return res;
                        }
                        r.Status = "Rejected";
                        if (!string.IsNullOrWhiteSpace(dto.Reason)) r.Reason = dto.Reason;
                        break;

                    case "Completed":
                        if (r.Status != "Approved")
                        {
                            res.Result = ResultValue.ModificationError;
                            res.Message = "Chỉ hoàn tất refund đã Approved";
                            return res;
                        }
                        if (string.IsNullOrWhiteSpace(dto.RefundTransactionId))
                        {
                            res.Result = ResultValue.Failed;
                            res.Message = "Thiếu RefundTransactionId khi hoàn tất";
                            return res;
                        }
                        r.Status = "Completed";
                        r.CompletionDate = DateTime.UtcNow;
                        r.RefundTransactionId = dto.RefundTransactionId;

                        break;

                    default:
                        res.Result = ResultValue.Failed;
                        res.Message = "Trạng thái không hợp lệ";
                        return res;
                }


                res.Result = await _dao.Update(r) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
                res.Data = r;
                return res;
            }
            catch (DbUpdateException)
            {
                res.Result = ResultValue.ModificationError;
                res.Message = ErrorMessage.ServerError;
                return res;
            }
            catch
            {
                res.Result = ResultValue.Failed;
                res.Message = ErrorMessage.ServerError;
                return res;
            }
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
