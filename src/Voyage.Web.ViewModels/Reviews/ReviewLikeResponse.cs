namespace Voyage.Web.ViewModels.Reviews
{
    public class ReviewLikeResponse
    {
        public bool Success { get; set; }

        public bool IsLiked { get; set; }

        public int Count { get; set; }

        public string? Message { get; set; }
    }
}
