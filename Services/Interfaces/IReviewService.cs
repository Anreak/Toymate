using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.ReviewDtos.InDto;
using Shared.Dtos.ReviewDtos.OutDto;

namespace Services.Interfaces
{
    public interface IReviewService
    {
        IQueryable<ReviewViewOutDto> GetAllReviews();
        Task<BaseResponseDto> GetReviewById(uint id);
        IQueryable<ReviewViewOutDto> GetReviewsByProductId(uint productId);
        IQueryable<ReviewViewOutDto> GetReviewsByUserId(Guid userId);
        Task<BaseResponseDto> InsertReview(InsertReviewInDto review);
        Task<BaseResponseDto> UpdateReview(UpdateReviewInDto review);
        Task<BaseResponseDto> DeleteReview(uint id);
    }
}


