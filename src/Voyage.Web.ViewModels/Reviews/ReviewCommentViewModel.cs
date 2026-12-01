namespace Voyage.Web.ViewModels.Reviews
{
    public class ReviewCommentViewModel
    {
        public int Id { get; set; }

        public string AuthorId { get; set; } = null!;

        public string AuthorName { get; set; } = null!;

        public string Content { get; set; } = null!;

        public DateTime CreatedOn { get; set; }

        public bool IsEdited { get; set; }

        public bool IsMine { get; set; }
    }
}
