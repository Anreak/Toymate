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

        public async Task<Review?> GetReviewById(int id)
        {
            return await dbContext.Reviews.FirstOrDefaultAsync(r => r.Id == id);
        }

        public IQueryable<Review> GetReviewsByProductId(int productId)
        {
            return dbContext.Reviews.Where(r => r.ProductId == productId);
        }

        public IQueryable<Review> GetReviewsByUserId(int userId)
        {
            return dbContext.Reviews.Where(r => r.UserId == userId);
        }

        public async Task InsertReview(Review review)
        {
            dbContext.Add(review);
            await dbContext.SaveChangesAsync();
        }

        public async Task UpdateReview(Review review)
        {
            dbContext.Attach(review);
            dbContext.Entry(review).State = EntityState.Modified;
            await dbContext.SaveChangesAsync();
        }

        public async Task DeleteReview(Review review)
        {
            dbContext.Remove(review);
            await dbContext.SaveChangesAsync();
        }
    }
}


