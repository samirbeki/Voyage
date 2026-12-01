using Voyage.Services.Results;
using Voyage.Web.ViewModels.Reviews;

namespace Voyage.Services.Contracts
{
    public interface IReviewCommentService
    {
        Task<ReviewCommentActionResult> AddAsync(int reviewId, string content, string userId);

        Task<ReviewCommentEditViewModel?> GetForEditAsync(int commentId, string userId);

        Task<ReviewCommentActionResult> EditAsync(int commentId, string content, string userId);

        Task<ReviewCommentActionResult> DeleteAsync(int commentId, string userId, bool canModerate);
    }
}
