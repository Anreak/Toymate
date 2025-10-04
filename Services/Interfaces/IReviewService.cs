using DAL.Models;
using Shared.Dtos;
using Shared.Dtos.ReviewDtos.InDto;

namespace Services.Interfaces
{
    public interface IReviewService
    {
        IQueryable<Review> GetAllReviews();
        Task<BaseResponseDto> GetReviewById(uint id);
        IQueryable<Review> GetReviewsByProductId(uint productId);
        IQueryable<Review> GetReviewsByUserId(Guid userId);
        Task<BaseResponseDto> InsertReview(InsertReviewInDto review);
        Task<BaseResponseDto> UpdateReview(UpdateReviewInDto review);
        Task<BaseResponseDto> DeleteReview(uint id);
    }
}


