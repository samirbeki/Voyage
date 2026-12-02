namespace Voyage.Services.Contracts
{
    public interface IReviewActivityNotifier
    {
        Task LikesChangedAsync(int destinationId, int reviewId, int count);

        Task CommentsChangedAsync(int destinationId, int reviewId);
    }
}
