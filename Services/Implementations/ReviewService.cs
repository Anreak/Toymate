using DAL.Implementations;
using DAL.Models;
using Services.Interfaces;
using Services.Utils;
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

        public async Task<Review?> GetReviewById(int id)
        {
            return await _reviewDAO.GetReviewById(id);
        }

        public IQueryable<Review> GetReviewsByProductId(int productId)
        {
            return _reviewDAO.GetReviewsByProductId(productId);
        }

        public IQueryable<Review> GetReviewsByUserId(int userId)
        {
            return _reviewDAO.GetReviewsByUserId(userId);
        }

        public async Task InsertReview(InsertReviewInDto dto)
        {
            var entity = AutoMapperConfig.Mapper.Map<Review>(dto);
            await _reviewDAO.InsertReview(entity);
        }

        public async Task UpdateReview(UpdateReviewInDto dto)
        {
            var entity = AutoMapperConfig.Mapper.Map<Review>(dto);
            await _reviewDAO.UpdateReview(entity);
        }

        public async Task DeleteReview(int id)
        {
            var entity = await _reviewDAO.GetReviewById(id);
            if (entity != null)
            {
                await _reviewDAO.DeleteReview(entity);
            }
        }
    }
}


