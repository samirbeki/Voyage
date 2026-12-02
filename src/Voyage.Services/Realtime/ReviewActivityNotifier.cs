using Microsoft.AspNetCore.SignalR;
using Voyage.Services.Contracts;

namespace Voyage.Services.Realtime
{
    public class ReviewActivityNotifier : IReviewActivityNotifier
    {
        public const string LikesChangedEvent = "LikesChanged";
        public const string CommentsChangedEvent = "CommentsChanged";

        private readonly IHubContext<DestinationHub> hubContext;

        public ReviewActivityNotifier(IHubContext<DestinationHub> hubContext)
        {
            this.hubContext = hubContext;
        }

        public Task LikesChangedAsync(int destinationId, int reviewId, int count)
        {
            return hubContext.Clients
                .Group(DestinationHub.GroupName(destinationId))
                .SendAsync(LikesChangedEvent, reviewId, count);
        }

        public Task CommentsChangedAsync(int destinationId, int reviewId)
        {
            return hubContext.Clients
                .Group(DestinationHub.GroupName(destinationId))
                .SendAsync(CommentsChangedEvent, reviewId);
        }
    }
}
