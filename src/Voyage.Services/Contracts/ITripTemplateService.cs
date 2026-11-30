using Voyage.Web.ViewModels.Trips;

namespace Voyage.Services.Contracts
{
    public interface ITripTemplateService
    {
        Task<TripFormViewModel?> GetFromTripAsync(int tripId, string userId);

        Task<TripFormViewModel?> GetFromSharedAsync(Guid token);

        Task<int> CopyPackingListAsync(int sourceTripId, int targetTripId, string userId);
    }
}
