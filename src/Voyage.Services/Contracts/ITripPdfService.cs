using Voyage.Services.Results;

namespace Voyage.Services.Contracts
{
    public interface ITripPdfService
    {
        Task<TripPdfFile?> CreateAsync(int tripId, string userId);
    }
}
