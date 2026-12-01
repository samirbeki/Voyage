using Microsoft.EntityFrameworkCore;
using Voyage.Common.Constants.Validation;
using Voyage.Data;
using Voyage.Data.Models;
using Voyage.Services.Contracts;
using Voyage.Services.Results;
using Voyage.Web.ViewModels.Reviews;

namespace Voyage.Services
{
    public class ReviewCommentService : IReviewCommentService
    {
        private readonly ApplicationDbContext dbContext;

        public ReviewCommentService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ReviewCommentActionResult> AddAsync(int reviewId, string content, string userId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userId);

            var review = await dbContext.Reviews
                .AsNoTracking()
                .Where(r => r.Id == reviewId && !r.IsHidden && !r.Destination.IsDeleted)
                .Select(r => new { r.Id, r.DestinationId })
                .FirstOrDefaultAsync();

            if (review == null)
            {
                return Fail(ReviewCommentResult.NotFound);
            }

            var result = new ReviewCommentActionResult
            {
                DestinationId = review.DestinationId,
                ReviewId = review.Id
            };

            string? text = Normalize(content);

            if (text == null)
            {
                result.Result = ReviewCommentResult.Invalid;
                return result;
            }

            dbContext.ReviewComments.Add(new ReviewComment
            {
                ReviewId = reviewId,
                AuthorId = userId,
                Content = text,
                CreatedOn = DateTime.UtcNow
            });

            await dbContext.SaveChangesAsync();

            result.Result = ReviewCommentResult.Success;
            return result;
        }

        public async Task<ReviewCommentEditViewModel?> GetForEditAsync(int commentId, string userId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userId);

            var comment = await dbContext.ReviewComments
                .AsNoTracking()
                .Where(c => c.Id == commentId && c.AuthorId == userId && !c.Review.Destination.IsDeleted)
                .Select(c => new ReviewCommentEditViewModel
                {
                    Id = c.Id,
                    Content = c.Content,
                    ReviewId = c.ReviewId,
                    DestinationId = c.Review.DestinationId,
                    DestinationName = c.Review.Destination.Name,
                    ReviewAuthorName = c.Review.Author.UserName!
                })
                .FirstOrDefaultAsync();

            if (comment != null)
            {
                comment.ReviewAuthorName = ToDisplayName(comment.ReviewAuthorName);
            }

            return comment;
        }

        public async Task<ReviewCommentActionResult> EditAsync(int commentId, string content, string userId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userId);

            var comment = await FindAsync(commentId);

            if (comment == null)
            {
                return Fail(ReviewCommentResult.NotFound);
            }

            var result = ToResult(comment);

            if (comment.AuthorId != userId)
            {
                result.Result = ReviewCommentResult.Forbidden;
                return result;
            }

            string? text = Normalize(content);

            if (text == null)
            {
                result.Result = ReviewCommentResult.Invalid;
                return result;
            }

            if (comment.Content != text)
            {
                comment.Content = text;
                comment.ModifiedOn = DateTime.UtcNow;

                await dbContext.SaveChangesAsync();
            }

            result.Result = ReviewCommentResult.Success;
            return result;
        }

        public async Task<ReviewCommentActionResult> DeleteAsync(int commentId, string userId, bool canModerate)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userId);

            var comment = await FindAsync(commentId);

            if (comment == null)
            {
                return Fail(ReviewCommentResult.NotFound);
            }

            var result = ToResult(comment);

            if (comment.AuthorId != userId && !canModerate)
            {
                result.Result = ReviewCommentResult.Forbidden;
                return result;
            }

            comment.IsDeleted = true;
            await dbContext.SaveChangesAsync();

            result.Result = ReviewCommentResult.Success;
            return result;
        }

        private async Task<ReviewComment?> FindAsync(int commentId)
        {
            return await dbContext.ReviewComments
                .Include(c => c.Review)
                .FirstOrDefaultAsync(c => c.Id == commentId);
        }

        private static ReviewCommentActionResult ToResult(ReviewComment comment)
        {
            return new ReviewCommentActionResult
            {
                DestinationId = comment.Review.DestinationId,
                ReviewId = comment.ReviewId
            };
        }

        private static ReviewCommentActionResult Fail(ReviewCommentResult result)
        {
            return new ReviewCommentActionResult { Result = result };
        }

        private static string? Normalize(string? content)
        {
            string text = content?.Trim() ?? string.Empty;

            return text.Length < ReviewCommentValidationConstants.ContentMinLength
                || text.Length > ReviewCommentValidationConstants.ContentMaxLength
                ? null
                : text;
        }

        private static string ToDisplayName(string userName)
        {
            int atIndex = userName.IndexOf('@');

            return atIndex > 0 ? userName[..atIndex] : userName;
        }
    }
}
