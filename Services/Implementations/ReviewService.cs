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

        public ReviewService(ReviewDAO reviewDAO)
        {
            _reviewDAO = reviewDAO;
        }

        public IQueryable<Review> GetAllReviews()
        {
            return _reviewDAO.GetAllReviews();
        }

        public async Task<BaseResponseDto> GetReviewById(uint id)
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
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public IQueryable<Review> GetReviewsByProductId(uint productId)
        {
            return _reviewDAO.GetReviewsByProductId(productId);
        }

        public IQueryable<Review> GetReviewsByUserId(Guid userId)
        {
            return _reviewDAO.GetReviewsByUserId(userId);
        }

        public async Task<BaseResponseDto> InsertReview(InsertReviewInDto dto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            var entity = AutoMapperConfig.Mapper.Map<Review>(dto);
            try
            {
                int affectedRow = await _reviewDAO.InsertReview(entity);
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        public async Task<BaseResponseDto> UpdateReview(UpdateReviewInDto dto)
        {
            BaseResponseDto baseResponseDto = new BaseResponseDto();
            try
            {
                var existingReview = await _reviewDAO.GetReviewById(dto.Id);
                if (existingReview == null)
                {
                    baseResponseDto.Result = ResultValue.NoData;
                    baseResponseDto.Message = ErrorMessage.ItemNotFound;
                }
                AutoMapperConfig.Mapper.Map(dto,existingReview);
                int affectedRow = await _reviewDAO.UpdateReview(existingReview);
                baseResponseDto.Result = affectedRow == 0 ? ResultValue.NoColumnChanged : ResultValue.Success;
            }
            catch (DbUpdateException ex)
            {
                baseResponseDto.Result = ResultValue.ModificationError;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }

        

        public async Task<BaseResponseDto> DeleteReview(uint id)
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
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            catch (Exception ex)
            {
                baseResponseDto.Result = ResultValue.Failed;
                baseResponseDto.Message = ErrorMessage.ServerError;
            }
            return baseResponseDto;
        }
    }
}


