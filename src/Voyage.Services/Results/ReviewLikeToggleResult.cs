namespace Voyage.Services.Results
{
    public class ReviewLikeToggleResult
    {
        public ReviewLikeResult Result { get; set; }

        public int DestinationId { get; set; }

        public bool IsLiked { get; set; }

        public int Count { get; set; }
    }
}
