using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Implementations
{
    public class ReviewDAO(MarketplaceDbContext dbContext)
    {
        public IQueryable<Review> GetAllReviews()
        {
            return dbContext.Reviews.Include(a => a.User);
        }

        public async Task<Review?> GetReviewById(uint id)
        {
            return await dbContext.Reviews.Include(a=>a.User).FirstOrDefaultAsync(r => r.Id == id);
        }

        public IQueryable<Review> GetReviewsByProductId(uint productId)
        {
            return dbContext.Reviews.Include(a => a.User).Where(r => r.ProductId == productId);
        }

        public IQueryable<Review> GetReviewsByUserId(Guid userId)
        {
            return dbContext.Reviews.Where(r => r.UserId == userId).Include(a => a.User);
        }

        public async Task<int> InsertReview(Review review)
        {
            dbContext.Add(review);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> UpdateReview(Review review)
        {
            dbContext.Update(review);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<int> DeleteReview(Review review)
        {
            dbContext.Remove(review);
            return await dbContext.SaveChangesAsync();
        }
    }
}


