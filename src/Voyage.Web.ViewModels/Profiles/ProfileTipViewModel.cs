namespace Voyage.Web.ViewModels.Profiles
{
    public class ProfileTipViewModel
    {
        public int Id { get; set; }

        public int DestinationId { get; set; }

        public string DestinationName { get; set; } = null!;

        public string Content { get; set; } = null!;

        public DateTime CreatedOn { get; set; }
    }
}
