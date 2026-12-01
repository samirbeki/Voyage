namespace Voyage.Web.ViewModels.Reviews
{
    public class ReviewViewModel
    {
        public int Id { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; } = null!;

        public string AuthorId { get; set; } = null!;

        public string AuthorName { get; set; } = null!;

        public DateTime CreatedOn { get; set; }

        public bool IsEdited { get; set; }

        public bool IsMine { get; set; }

        public bool IsHidden { get; set; }

        public bool IsExpert { get; set; }

        public int LikesCount { get; set; }

        public bool IsLiked { get; set; }

        public List<ReviewCommentViewModel> Comments { get; set; }
            = new List<ReviewCommentViewModel>();
    }
}
