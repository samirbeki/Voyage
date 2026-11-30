using Microsoft.EntityFrameworkCore;
using Voyage.Data;
using Voyage.Data.Models;
using Voyage.Data.Models.Enums;
using Voyage.Services.Tests.Infrastructure;
using Xunit;

using static Voyage.Services.Tests.Infrastructure.TestData;

namespace Voyage.Services.Tests
{
    public class TripTemplateServiceTests : IDisposable
    {
        private readonly ApplicationDbContext dbContext;
        private readonly TripTemplateService service;

        public TripTemplateServiceTests()
        {
            dbContext = TestDbContextFactory.Create();
            service = new TripTemplateService(dbContext);
        }

        public void Dispose()
        {
            dbContext.Dispose();
        }

        [Fact]
        public async Task GetFromTripAsync_OwnTrip_CopiesTheTripDetails()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var category = await AddCategoryAsync(dbContext, "City Break");
            var rome = await AddDestinationAsync(dbContext, category.Id, "Rome", "Italy");
            var florence = await AddDestinationAsync(dbContext, category.Id, "Florence", "Italy");
            var trip = await AddTripAsync(dbContext, user.Id, "Summer in Italy", -40, 6, 1800m, rome.Id, florence.Id);
            trip.Description = "A week of food, history and long walks.";
            trip.CoverImageUrl = "/images/destinations/rome.jpg";
            await dbContext.SaveChangesAsync();

            var result = await service.GetFromTripAsync(trip.Id, user.Id);

            Assert.NotNull(result);
            Assert.Equal("Summer in Italy", result.Title);
            Assert.Equal("A week of food, history and long walks.", result.Description);
            Assert.Equal(1800m, result.Budget);
            Assert.Equal("/images/destinations/rome.jpg", result.CoverImageUrl);
            Assert.Equal(new[] { rome.Id, florence.Id }, result.SelectedDestinationIds.OrderBy(id => id));
            Assert.Equal(trip.Id, result.TemplateTripId);
            Assert.Equal("Summer in Italy", result.TemplateTitle);
        }

        [Fact]
        public async Task GetFromTripAsync_StartsTodayAndKeepsTheLength()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var trip = await AddTripAsync(dbContext, user.Id, "Summer in Italy", -40, 6);

            var result = await service.GetFromTripAsync(trip.Id, user.Id);

            Assert.NotNull(result);
            Assert.Equal(DateTime.Today, result.StartDate);
            Assert.Equal(DateTime.Today.AddDays(6), result.EndDate);
        }

        [Fact]
        public async Task GetFromTripAsync_SkipsDeletedDestinations()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var category = await AddCategoryAsync(dbContext, "City Break");
            var rome = await AddDestinationAsync(dbContext, category.Id, "Rome", "Italy");
            var closed = await AddDestinationAsync(dbContext, category.Id, "Closed", "Italy", isDeleted: true);
            var trip = await AddTripAsync(dbContext, user.Id, "Italy", 10, 5, 1000m, rome.Id, closed.Id);

            var result = await service.GetFromTripAsync(trip.Id, user.Id);

            Assert.NotNull(result);
            Assert.Equal(new[] { rome.Id }, result.SelectedDestinationIds);
        }

        [Fact]
        public async Task GetFromTripAsync_TripOfAnotherUser_ReturnsNull()
        {
            var owner = await AddUserAsync(dbContext, "maria@voyage.test");
            var stranger = await AddUserAsync(dbContext, "stranger@voyage.test");
            var trip = await AddTripAsync(dbContext, owner.Id);

            Assert.Null(await service.GetFromTripAsync(trip.Id, stranger.Id));
        }

        [Fact]
        public async Task GetFromTripAsync_MissingTrip_ReturnsNull()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");

            Assert.Null(await service.GetFromTripAsync(999, user.Id));
        }

        [Fact]
        public async Task GetFromSharedAsync_SharedTrip_CopiesTheTripWithoutThePackingList()
        {
            var owner = await AddUserAsync(dbContext, "maria@voyage.test");
            var category = await AddCategoryAsync(dbContext, "City Break");
            var rome = await AddDestinationAsync(dbContext, category.Id, "Rome", "Italy");
            var trip = await AddTripAsync(dbContext, owner.Id, "Summer in Italy", 20, 3, 900m, rome.Id);
            trip.ShareToken = Guid.NewGuid();
            await dbContext.SaveChangesAsync();

            var result = await service.GetFromSharedAsync(trip.ShareToken.Value);

            Assert.NotNull(result);
            Assert.Equal("Summer in Italy", result.Title);
            Assert.Equal(900m, result.Budget);
            Assert.Equal(new[] { rome.Id }, result.SelectedDestinationIds);
            Assert.Equal(DateTime.Today.AddDays(3), result.EndDate);
            Assert.Null(result.TemplateTripId);
            Assert.Equal("Summer in Italy", result.TemplateTitle);
        }

        [Fact]
        public async Task GetFromSharedAsync_UnknownToken_ReturnsNull()
        {
            var owner = await AddUserAsync(dbContext, "maria@voyage.test");
            await AddTripAsync(dbContext, owner.Id);

            Assert.Null(await service.GetFromSharedAsync(Guid.NewGuid()));
        }

        [Fact]
        public async Task GetFromSharedAsync_EmptyToken_ReturnsNull()
        {
            Assert.Null(await service.GetFromSharedAsync(Guid.Empty));
        }

        [Fact]
        public async Task CopyPackingListAsync_CopiesItemsAsNotPacked()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var source = await AddTripAsync(dbContext, user.Id, "Old trip", -30);
            var target = await AddTripAsync(dbContext, user.Id, "New trip", 20);
            AddPackingItem(source.Id, "Passport", 1, PackingCategory.Documents, true);
            AddPackingItem(source.Id, "T-shirt", 4, PackingCategory.Clothing, false);
            await dbContext.SaveChangesAsync();

            var copied = await service.CopyPackingListAsync(source.Id, target.Id, user.Id);

            var items = await dbContext.PackingItems
                .AsNoTracking()
                .Where(p => p.TripId == target.Id)
                .OrderBy(p => p.Name)
                .ToListAsync();

            Assert.Equal(2, copied);
            Assert.Equal(new[] { "Passport", "T-shirt" }, items.Select(p => p.Name));
            Assert.Equal(new[] { 1, 4 }, items.Select(p => p.Quantity));
            Assert.Equal(new[] { PackingCategory.Documents, PackingCategory.Clothing }, items.Select(p => p.Category));
            Assert.All(items, p => Assert.False(p.IsPacked));
        }

        [Fact]
        public async Task CopyPackingListAsync_KeepsTheOriginalList()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var source = await AddTripAsync(dbContext, user.Id, "Old trip", -30);
            var target = await AddTripAsync(dbContext, user.Id, "New trip", 20);
            AddPackingItem(source.Id, "Passport", 1, PackingCategory.Documents, true);
            await dbContext.SaveChangesAsync();

            await service.CopyPackingListAsync(source.Id, target.Id, user.Id);

            var original = await dbContext.PackingItems.AsNoTracking().SingleAsync(p => p.TripId == source.Id);
            Assert.True(original.IsPacked);
        }

        [Fact]
        public async Task CopyPackingListAsync_SourceOfAnotherUser_CopiesNothing()
        {
            var owner = await AddUserAsync(dbContext, "maria@voyage.test");
            var stranger = await AddUserAsync(dbContext, "stranger@voyage.test");
            var source = await AddTripAsync(dbContext, owner.Id, "Maria's trip");
            var target = await AddTripAsync(dbContext, stranger.Id, "Stranger's trip");
            AddPackingItem(source.Id, "Passport", 1, PackingCategory.Documents, false);
            await dbContext.SaveChangesAsync();

            var copied = await service.CopyPackingListAsync(source.Id, target.Id, stranger.Id);

            Assert.Equal(0, copied);
            Assert.False(await dbContext.PackingItems.AnyAsync(p => p.TripId == target.Id));
        }

        [Fact]
        public async Task CopyPackingListAsync_TargetOfAnotherUser_CopiesNothing()
        {
            var owner = await AddUserAsync(dbContext, "maria@voyage.test");
            var stranger = await AddUserAsync(dbContext, "stranger@voyage.test");
            var source = await AddTripAsync(dbContext, owner.Id, "Maria's trip");
            var target = await AddTripAsync(dbContext, stranger.Id, "Stranger's trip");
            AddPackingItem(source.Id, "Passport", 1, PackingCategory.Documents, false);
            await dbContext.SaveChangesAsync();

            var copied = await service.CopyPackingListAsync(source.Id, target.Id, owner.Id);

            Assert.Equal(0, copied);
            Assert.False(await dbContext.PackingItems.AnyAsync(p => p.TripId == target.Id));
        }

        [Fact]
        public async Task CopyPackingListAsync_SameTrip_CopiesNothing()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var trip = await AddTripAsync(dbContext, user.Id);
            AddPackingItem(trip.Id, "Passport", 1, PackingCategory.Documents, false);
            await dbContext.SaveChangesAsync();

            var copied = await service.CopyPackingListAsync(trip.Id, trip.Id, user.Id);

            Assert.Equal(0, copied);
            Assert.Equal(1, await dbContext.PackingItems.CountAsync());
        }

        [Fact]
        public async Task CopyPackingListAsync_EmptyList_ReturnsZero()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var source = await AddTripAsync(dbContext, user.Id, "Old trip", -30);
            var target = await AddTripAsync(dbContext, user.Id, "New trip", 20);

            Assert.Equal(0, await service.CopyPackingListAsync(source.Id, target.Id, user.Id));
        }

        private void AddPackingItem(int tripId, string name, int quantity, PackingCategory category, bool isPacked)
        {
            dbContext.PackingItems.Add(new PackingItem
            {
                TripId = tripId,
                Name = name,
                Quantity = quantity,
                Category = category,
                IsPacked = isPacked,
                CreatedOn = DateTime.UtcNow
            });
        }
    }
}
