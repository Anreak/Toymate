using DAL.Models;
using Shared.Dtos.ReviewDtos.InDto;

namespace Services.Interfaces
{
    public interface IReviewService
    {
        IQueryable<Review> GetAllReviews();
        Task<Review?> GetReviewById(int id);
        IQueryable<Review> GetReviewsByProductId(int productId);
        IQueryable<Review> GetReviewsByUserId(int userId);
        Task InsertReview(InsertReviewInDto review);
        Task UpdateReview(UpdateReviewInDto review);
        Task DeleteReview(int id);
    }
}


