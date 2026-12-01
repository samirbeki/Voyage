namespace Voyage.Common.Messages
{
    public static class SuccessMessages
    {
        public const string DestinationAdded = "Destination added successfully.";
        public const string DestinationUpdated = "Destination updated successfully.";
        public const string DestinationDeleted = "Destination deleted successfully.";

        public const string CategoryAdded = "Category added successfully.";
        public const string CategoryUpdated = "Category updated successfully.";
        public const string CategoryDeleted = "Category deleted successfully.";

        public const string TripCreated = "Trip created successfully.";
        public const string TripUpdated = "Trip updated successfully.";
        public const string TripDeleted = "Trip deleted successfully.";

        public const string TripCreatedWithPacking =
            "Trip created successfully. {0} packing item(s) were copied from the original trip.";

        public const string ExpenseAdded = "Expense added successfully.";
        public const string ExpenseUpdated = "Expense updated successfully.";
        public const string ExpenseDeleted = "Expense deleted successfully.";

        public const string ReviewCreated = "Your review was published.";
        public const string ReviewUpdated = "Your review was updated.";
        public const string ReviewDeleted = "Your review was deleted.";

        public const string ReviewHidden = "The review is now hidden.";
        public const string ReviewShown = "The review is visible again.";
        public const string ReviewDeletedByModerator = "The review was deleted.";

        public const string CommentAdded = "Your comment was posted.";
        public const string CommentUpdated = "Your comment was updated.";
        public const string CommentDeleted = "The comment was deleted.";

        public const string FavoriteAdded = "Destination saved to your favorites.";
        public const string FavoriteRemoved = "Destination removed from your favorites.";

        public const string PackingItemAdded = "\"{0}\" was added to your packing list.";
        public const string PackingItemUpdated = "\"{0}\" was updated.";
        public const string PackingItemDeleted = "The item was removed from your packing list.";

        public const string EssentialsAdded =
            "{0} essential item(s) added to your packing list.";

        public const string EssentialsAlreadyAdded =
            "All essential items are already in your packing list.";

        public const string PackingUnpackedAll =
            "{0} item(s) marked as not packed.";

        public const string PackingNothingToUnpack =
            "No items are packed yet.";

        public const string TravelExpertGranted =
            "{0} is now a Travel Expert.";

        public const string TravelExpertRemoved =
            "{0} is no longer a Travel Expert.";

        public const string ExpertTipCreated = "Your expert tip was published.";
        public const string ExpertTipUpdated = "Your expert tip was updated.";
        public const string ExpertTipDeleted = "Your expert tip was deleted.";
        public const string ExpertTipDeletedByModerator = "The expert tip was removed.";

        public const string TripShared =
            "Share link created. Anyone with the link can view this trip.";

        public const string TripShareLinkRegenerated =
            "A new share link was created. The old link no longer works.";

        public const string TripSharingStopped =
            "Sharing is turned off. The link no longer works.";
    }
}
