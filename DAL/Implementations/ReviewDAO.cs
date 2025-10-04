using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class ReviewDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Review> GetAllReviews()
        {
            return dbContext.Reviews;
        }

        public async Task<Review?> GetReviewById(uint id)
        {
            return await dbContext.Reviews.FirstOrDefaultAsync(r => r.Id == id);
        }

        public IQueryable<Review> GetReviewsByProductId(uint productId)
        {
            return dbContext.Reviews.Where(r => r.ProductId == productId);
        }

        public IQueryable<Review> GetReviewsByUserId(Guid userId)
        {
            return dbContext.Reviews.Where(r => r.UserId == userId);
        }

        public async Task<int> InsertReview(Review review)
        {
            dbContext.Add(review);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> UpdateReview(Review review)
        {
            dbContext.Attach(review);
            dbContext.Entry(review).State = EntityState.Modified;
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> DeleteReview(Review review)
        {
            dbContext.Remove(review);
            return await dbContext.SaveChangesAsync();
        }
    }
}


