using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.ReviewDtos.InDto;
using Shared.Dtos.ReviewDtos.OutDto;

namespace Services.Implementations
{
    public class ReviewService : IReviewService
    {
        private readonly ReviewDAO _reviewDAO;
        private readonly OrderDAO _orderDAO;

        public ReviewService(ReviewDAO reviewDAO, OrderDAO orderDAO)
        {
            _reviewDAO = reviewDAO;
            _orderDAO = orderDAO;
        }

        public IQueryable<ReviewViewOutDto> GetAllReviews()
            => _reviewDAO.GetAllReviews().OrderByDescending(r => r.CreatedAt).AsNoTracking().Select(a=>new ReviewViewOutDto
            {
                Comment = a.Comment,
                CreatedAt = a.CreatedAt,
                Id = a.Id,
                ProductId = a.ProductId,
                Rating = a.Rating,
                UserId = a.UserId,
                UserName = a.User.UserName,
            });

        public async Task<BaseResponseDto> GetReviewById(uint id)
        {
            var res = new BaseResponseDto();
            try
            {
                var a = await _reviewDAO.GetReviewById(id);
                if (a == null)
                {
                    res.Result = ResultValue.NoData;
                    return res;
                }
                res.Data = new ReviewViewOutDto
                {
                    Comment = a.Comment,
                    CreatedAt = a.CreatedAt,
                    Id = a.Id,
                    ProductId = a.ProductId,
                    Rating = a.Rating,
                    UserId = a.UserId,
                    UserName = a.User.UserName,
                };
                res.Result = ResultValue.Success;
            }
            catch
            {
                res.Result = ResultValue.Failed;
                res.Message = ErrorMessage.ServerError;
            }
            return res;
        }

        public IQueryable<ReviewViewOutDto> GetReviewsByProductId(uint productId)
            => _reviewDAO.GetReviewsByProductId(productId).OrderByDescending(r => r.CreatedAt).AsNoTracking().Select(a => new ReviewViewOutDto
            {
                Comment = a.Comment,
                CreatedAt = a.CreatedAt,
                Id = a.Id,
                ProductId = a.ProductId,
                Rating = a.Rating,
                UserId = a.UserId,
                UserName = a.User.UserName,
            });

        public IQueryable<ReviewViewOutDto> GetReviewsByUserId(Guid userId)
            => _reviewDAO.GetReviewsByUserId(userId).OrderByDescending(r => r.CreatedAt).AsNoTracking().Select(a => new ReviewViewOutDto
            {
                Comment = a.Comment,
                CreatedAt = a.CreatedAt,
                Id = a.Id,
                ProductId = a.ProductId,
                Rating = a.Rating,
                UserId = a.UserId,
                UserName = a.User.UserName,
            });

        public async Task<BaseResponseDto> InsertReview(InsertReviewInDto dto)
        {
            var res = new BaseResponseDto();

            if (dto.Rating < 1 || dto.Rating > 5)
            {
                res.Result = ResultValue.Failed;
                res.Message = "Rating phải trong khoảng 1..5";
                return res;
            }

            try
            {
                bool dup = _reviewDAO.GetReviewsByProductId((uint)dto.ProductId).Any(r => r.UserId == dto.UserId);
                if (dup)
                {
                    res.Result = ResultValue.ModificationError;
                    res.Message = "Bạn đã review sản phẩm này. Hãy dùng chức năng cập nhật.";
                    return res;
                }

                var order = _orderDAO.GetByUserId(dto.UserId);
                if (order == null)
                {
                    res.Result = ResultValue.Failed;
                    res.Message = "Bạn chưa order sản phẩm này !";
                    return res;
                }
                bool check = false;
                foreach (var r in order)
                {
                    foreach(var r2 in r.SellerOrders)
                    {
                        foreach(var r3 in r2.Orderitems)
                        {
                            if (r3.ProductId == dto.ProductId)
                            check = true;
                        }
                    }
                }
                if (!check)
                {
                    res.Result = ResultValue.Failed;
                    res.Message = "Bạn chưa order sản phẩm này !";
                    return res;
                }
                var entity = AutoMapperConfig.Mapper.Map<Review>(dto);
                entity.CreatedAt = DateTime.UtcNow;

                int affected = await _reviewDAO.InsertReview(entity);
                res.Result = affected == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
                res.Data = AutoMapperConfig.Mapper.Map<ReviewViewOutDto>(entity);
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

        public async Task<BaseResponseDto> UpdateReview(UpdateReviewInDto dto)
        {
            var res = new BaseResponseDto();
            try
            {
                if (dto.Rating < 1 || dto.Rating > 5)
                {
                    res.Result = ResultValue.Failed;
                    res.Message = "Rating phải trong khoảng 1..5";
                    return res;
                }

                var existing = await _reviewDAO.GetReviewById(dto.Id);
                if (existing == null)
                {
                    res.Result = ResultValue.NoData;
                    res.Message = ErrorMessage.ItemNotFound;
                    return res;
                }

                if (existing.UserId != dto.UserId)
                {
                    res.Result = ResultValue.ModificationError;
                    res.Message = "Bạn không có quyền sửa review này";
                    return res;
                }

                AutoMapperConfig.Mapper.Map(dto, existing);
                int affected = await _reviewDAO.UpdateReview(existing);
                res.Result = affected == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
                res.Data = AutoMapperConfig.Mapper.Map<ReviewViewOutDto>(existing);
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

        public async Task<BaseResponseDto> DeleteReview(uint id)
        {
            var res = new BaseResponseDto();
            try
            {
                var entity = await _reviewDAO.GetReviewById(id);
                if (entity == null)
                {
                    res.Result = ResultValue.NoData;
                    res.Message = ErrorMessage.ItemNotFound;
                    return res;
                }

                int affected = await _reviewDAO.DeleteReview(entity);
                res.Result = affected == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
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
    }
}
