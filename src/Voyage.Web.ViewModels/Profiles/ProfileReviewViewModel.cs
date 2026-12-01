namespace Voyage.Web.ViewModels.Profiles
{
    public class ProfileReviewViewModel
    {
        public int Id { get; set; }

        public int DestinationId { get; set; }

        public string DestinationName { get; set; } = null!;

        public string Country { get; set; } = null!;

        public int Rating { get; set; }

        public string Comment { get; set; } = null!;

        public DateTime CreatedOn { get; set; }

        public bool IsEdited { get; set; }

        public int LikesCount { get; set; }
    }
}
