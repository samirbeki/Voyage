using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Voyage.Data;
using Voyage.Data.Models;
using Voyage.Services.Contracts;
using Voyage.Services.Results;

namespace Voyage.Services
{
    public class ReviewLikeService : IReviewLikeService
    {
        private readonly ApplicationDbContext dbContext;

        public ReviewLikeService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ReviewLikeToggleResult> ToggleAsync(int reviewId, string userId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userId);

            var review = await dbContext.Reviews
                .AsNoTracking()
                .Where(r => r.Id == reviewId && !r.IsHidden && !r.Destination.IsDeleted)
                .Select(r => new { r.AuthorId, r.DestinationId })
                .FirstOrDefaultAsync();

            if (review == null)
            {
                return new ReviewLikeToggleResult
                {
                    Result = ReviewLikeResult.ReviewNotFound
                };
            }

            if (review.AuthorId == userId)
            {
                return new ReviewLikeToggleResult
                {
                    Result = ReviewLikeResult.OwnReview,
                    DestinationId = review.DestinationId,
                    Count = await CountAsync(reviewId)
                };
            }

            var like = await dbContext.ReviewLikes
                .FirstOrDefaultAsync(l => l.ReviewId == reviewId && l.UserId == userId);

            bool isLiked = like == null;

            if (like == null)
            {
                like = new ReviewLike
                {
                    ReviewId = reviewId,
                    UserId = userId,
                    LikedOn = DateTime.UtcNow
                };

                dbContext.ReviewLikes.Add(like);
            }
            else
            {
                dbContext.ReviewLikes.Remove(like);
            }

            try
            {
                await dbContext.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                dbContext.Entry(like).State = EntityState.Detached;
                isLiked = false;
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException { Number: 2627 or 2601 })
            {
                dbContext.Entry(like).State = EntityState.Detached;
                isLiked = true;
            }

            return new ReviewLikeToggleResult
            {
                Result = ReviewLikeResult.Success,
                DestinationId = review.DestinationId,
                IsLiked = isLiked,
                Count = await CountAsync(reviewId)
            };
        }

        private async Task<int> CountAsync(int reviewId)
        {
            return await dbContext.ReviewLikes.CountAsync(l => l.ReviewId == reviewId);
        }
    }
}
