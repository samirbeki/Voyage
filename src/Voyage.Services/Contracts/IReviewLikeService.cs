using Voyage.Services.Results;

namespace Voyage.Services.Contracts
{
    public interface IReviewLikeService
    {
        Task<ReviewLikeToggleResult> ToggleAsync(int reviewId, string userId);
    }
}
