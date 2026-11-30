using Microsoft.EntityFrameworkCore;
using Voyage.Data;
using Voyage.Data.Models;
using Voyage.Services.Contracts;
using Voyage.Web.ViewModels.Trips;

namespace Voyage.Services
{
    public class TripTemplateService : ITripTemplateService
    {
        private readonly ApplicationDbContext dbContext;

        public TripTemplateService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<TripFormViewModel?> GetFromTripAsync(int tripId, string userId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userId);

            var model = await BuildTemplateAsync(
                dbContext.Trips.Where(t => t.Id == tripId && t.OwnerId == userId));

            if (model != null)
            {
                model.TemplateTripId = tripId;
            }

            return model;
        }

        public async Task<TripFormViewModel?> GetFromSharedAsync(Guid token)
        {
            if (token == Guid.Empty)
            {
                return null;
            }

            return await BuildTemplateAsync(
                dbContext.Trips.Where(t => t.ShareToken == token));
        }

        public async Task<int> CopyPackingListAsync(int sourceTripId, int targetTripId, string userId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userId);

            if (sourceTripId == targetTripId)
            {
                return 0;
            }

            var ownedTrips = await dbContext.Trips
                .CountAsync(t => (t.Id == sourceTripId || t.Id == targetTripId)
                    && t.OwnerId == userId);

            if (ownedTrips != 2)
            {
                return 0;
            }

            var items = await dbContext.PackingItems
                .AsNoTracking()
                .Where(p => p.TripId == sourceTripId)
                .OrderBy(p => p.Id)
                .ToListAsync();

            var now = DateTime.UtcNow;

            foreach (var item in items)
            {
                dbContext.PackingItems.Add(new PackingItem
                {
                    TripId = targetTripId,
                    Name = item.Name,
                    Quantity = item.Quantity,
                    Category = item.Category,
                    IsPacked = false,
                    CreatedOn = now
                });
            }

            await dbContext.SaveChangesAsync();

            return items.Count;
        }

        private static async Task<TripFormViewModel?> BuildTemplateAsync(IQueryable<Trip> trips)
        {
            var trip = await trips
                .AsNoTracking()
                .Select(t => new
                {
                    t.Title,
                    t.Description,
                    t.StartDate,
                    t.EndDate,
                    t.Budget,
                    t.CoverImageUrl,
                    DestinationIds = t.TripDestinations
                        .Where(td => !td.Destination.IsDeleted)
                        .Select(td => td.DestinationId)
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (trip == null)
            {
                return null;
            }

            var startDate = DateTime.Today;

            return new TripFormViewModel
            {
                Title = trip.Title,
                Description = trip.Description,
                StartDate = startDate,
                EndDate = startDate.Add(trip.EndDate.Date - trip.StartDate.Date),
                Budget = trip.Budget,
                CoverImageUrl = trip.CoverImageUrl,
                SelectedDestinationIds = trip.DestinationIds,
                TemplateTitle = trip.Title
            };
        }
    }
}
