namespace Voyage.Web.ViewModels.Profiles
{
    public class PublicProfileViewModel
    {
        public string Id { get; set; } = null!;

        public string DisplayName { get; set; } = null!;

        public bool IsTravelExpert { get; set; }

        public bool IsMine { get; set; }

        public int ReviewsCount { get; set; }

        public double AverageRating { get; set; }

        public int LikesReceived { get; set; }

        public int CountriesCount { get; set; }

        public IEnumerable<ProfileReviewViewModel> Reviews { get; set; }
            = new List<ProfileReviewViewModel>();

        public IEnumerable<ProfileTipViewModel> ExpertTips { get; set; }
            = new List<ProfileTipViewModel>();
    }
}
