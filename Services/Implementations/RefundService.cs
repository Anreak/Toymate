using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.RefundDtos;
using Shared.Dtos.RefundDtos.OutDto;

namespace Services.Implementations
{
    public class RefundService : IRefundService
    {
        private readonly RefundDAO _dao;
        private readonly SellerOrderDAO _sellerOrderDao;

        public RefundService(RefundDAO dao, SellerOrderDAO orderDao)
        {
            _dao = dao;
            _sellerOrderDao = orderDao;
        }

        public IQueryable<RefundViewOutDto> GetAll()
            => _dao.GetAll().Select(a=> new RefundViewOutDto
            {
                OrderId = a.OrderId,
                Amount = a.Amount,
                CompletionDate = a.CompletionDate,
                Id= a.Id,
                Reason = a.Reason,
                RefundTransactionId = a.RefundTransactionId,
                RequestDate = a.RequestDate,
                Status = a.Status,
                UserId = a.UserId
            });

        public async Task<BaseResponseDto> GetById(uint id)
        {
            var res = new BaseResponseDto();
            var entity = await _dao.GetById(id);
            if (entity == null)
            {
                res.Result = ResultValue.NoData;
                return res;
            }
            res.Result = ResultValue.Success;
            res.Data = AutoMapperConfig.Mapper.Map<RefundViewOutDto>(entity);
            return res;
        }

        public async Task<BaseResponseDto> Insert(RefundInsertDto dto)
        {
            var res = new BaseResponseDto();
            try
            {
                var order = await _sellerOrderDao.GetSellerOrdersByIdAndUserId(dto.OrderId);
                if (order == null)
                {
                    res.Result = ResultValue.Failed;
                    res.Message = "Không tìm thấy đơn hàng của bạn";
                    return res;
                }

                if (dto.Amount <= 0 || dto.Amount > order.NetPayoutAmount)
                {
                    res.Result = ResultValue.Failed;
                    res.Message = "Số tiền hoàn không hợp lệ";
                    return res;
                }

                var refun = await _dao.GetById(dto.OrderId);
                if (refun!=null)
                {
                    res.Result = ResultValue.ModificationError;
                    res.Message = "Đã có yêu cầu hoàn tiền tồn tại";
                    return res;
                }

                var entity = new Refund
                {
                    OrderId = dto.OrderId,
                    UserId = dto.UserId,
                    Amount = dto.Amount,
                    Reason = dto.Reason ?? string.Empty,
                    Status = "Pending",
                    RequestDate = DateTime.UtcNow
                };

                var changed = await _dao.Insert(entity);
                res.Result = changed == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch
            {
                res.Result = ResultValue.Failed;
                res.Message = ErrorMessage.ServerError;
            }
            return res;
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

                var changed = await _dao.Update(r);
                res.Result = changed == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (DbUpdateException)
            {
                res.Result = ResultValue.ModificationError;
                res.Message = ErrorMessage.ServerError;
            }
            catch
            {
                res.Result = ResultValue.Failed;
                res.Message = ErrorMessage.ServerError;
            }
            return res;
        }

        public async Task<BaseResponseDto> Delete(uint id)
        {
            var res = new BaseResponseDto();
            var entity = await _dao.GetById(id);
            if (entity == null)
            {
                res.Result = ResultValue.NoData;
                return res;
            }
            res.Result = await _dao.Delete(entity) > 0 ? ResultValue.Success : ResultValue.NoColumnChanged;
            return res;
        }
    }
}
