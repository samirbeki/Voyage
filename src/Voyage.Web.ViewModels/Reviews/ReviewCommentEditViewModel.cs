namespace Voyage.Web.ViewModels.Reviews
{
    public class ReviewCommentEditViewModel : ReviewCommentFormModel
    {
        public int Id { get; set; }

        public int DestinationId { get; set; }

        public string DestinationName { get; set; } = null!;

        public int ReviewId { get; set; }

        public string ReviewAuthorName { get; set; } = null!;
    }
}
