using DAL.Implementations;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.Utils;
using Shared.Constants;
using Shared.Dtos;
using Shared.Dtos.ReviewDtos.InDto;

namespace Services.Implementations
{
    public class ReviewService : IReviewService
    {
        private readonly ReviewDAO _reviewDAO;
        private readonly MarketplaceDbContext _dbContext;

        public ReviewService(ReviewDAO reviewDAO, MarketplaceDbContext dbContext)
        {
            _reviewDAO = reviewDAO;
            _dbContext = dbContext;
        }

        public IQueryable<Review> GetAllReviews()
        {
            return _reviewDAO.GetAllReviews();
        }

        public async Task<BaseResponseDto> GetReviewById(int id)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                baseResponseDto.Data = await _reviewDAO.GetReviewById(id);
                baseResponseDto.Result = baseResponseDto.Data == null ? ResultValue.NoData : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ex.Message;
            }
            return baseResponseDto;
        }

        public IQueryable<Review> GetReviewsByProductId(int productId)
        {
            return _reviewDAO.GetReviewsByProductId(productId);
        }

        public IQueryable<Review> GetReviewsByUserId(int userId)
        {
            return _reviewDAO.GetReviewsByUserId(userId);
        }

        public async Task<BaseResponseDto> InsertReview(InsertReviewInDto dto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            var entity = AutoMapperConfig.Mapper.Map<Review>(dto);
            try
            {
                if (!await ValidateForeignKeys(entity, baseResponseDto)) return baseResponseDto;
                int affectedRow = await _reviewDAO.InsertReview(entity);
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ex.Message;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> UpdateReview(UpdateReviewInDto dto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            var entity = AutoMapperConfig.Mapper.Map<Review>(dto);
            try
            {
                if (await _reviewDAO.GetReviewById(entity.Id) == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                }
                if (!await ValidateForeignKeys(entity, baseResponseDto)) return baseResponseDto;
                int affectedRow = await _reviewDAO.UpdateReview(entity);
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (DbUpdateException ex)
            {
                baseResponseDto.Result = ResultValue.ModificationError;
                baseResponseDto.Message = ex.Message;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ex.Message;
            }
            return baseResponseDto;
        }

        private async Task<bool> ValidateForeignKeys(Review review, BaseResponseDto baseResponseDto)
        {
            bool productExists = await _dbContext.Products.AnyAsync(p => p.Id == review.ProductId);
            bool userExists = await _dbContext.Users.AnyAsync(u => u.Id == review.UserId);
            if (!(productExists && userExists))
            {
                baseResponseDto.Result = ResultValue.NoData;
                baseResponseDto.Message = !productExists ? ErrorMessage.ProductNotFound : ErrorMessage.UserNotFound;
                return false;
            }
            return true;
        }

        public async Task<BaseResponseDto> DeleteReview(int id)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                var entity = await _reviewDAO.GetReviewById(id);
                if (entity != null)
                {
                    int affectedRow = await _reviewDAO.DeleteReview(entity);
                    baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
                }
                else
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                }
            }
            catch (DbUpdateException ex)
            {
                baseResponseDto.Result = ResultValue.ModificationError;
                baseResponseDto.Message = ex.Message;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ex.Message;
            }
            return baseResponseDto;
        }
    }
}


