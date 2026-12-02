using Voyage.Common.Constants;
using Voyage.Common.Utilities;
using Voyage.Data;
using Voyage.Data.Models;
using Voyage.Services.Tests.Infrastructure;
using Voyage.Web.ViewModels.Enums;
using Xunit;

using static Voyage.Services.Tests.Infrastructure.TestData;

namespace Voyage.Services.Tests
{
    public class DestinationNearbyTests : IDisposable
    {
        private const double SofiaLatitude = 42.70;
        private const double SofiaLongitude = 23.32;

        private readonly ApplicationDbContext dbContext;
        private readonly DestinationService service;

        public DestinationNearbyTests()
        {
            dbContext = TestDbContextFactory.Create();
            service = new DestinationService(dbContext);
        }

        public void Dispose()
        {
            dbContext.Dispose();
        }

        [Fact]
        public async Task GetAllAsync_Nearest_OrdersByDistance()
        {
            var category = await AddCategoryAsync(dbContext, "Mixed");
            await AddPlaceAsync(category.Id, "Bali", "Indonesia", -8.34, 115.09);
            await AddPlaceAsync(category.Id, "Rome", "Italy", 41.90, 12.50);
            await AddPlaceAsync(category.Id, "Bansko", "Bulgaria", 41.84, 23.49);

            var result = await service.GetAllAsync(null, null, 1, DestinationSorting.Nearest, SofiaLatitude, SofiaLongitude);

            Assert.Equal(DestinationSorting.Nearest, result.Sorting);
            Assert.Equal(new[] { "Bansko", "Rome", "Bali" }, result.Destinations.Select(d => d.Name));
        }

        [Fact]
        public async Task GetAllAsync_Nearest_ShowsTheDistance()
        {
            var category = await AddCategoryAsync(dbContext, "Mixed");
            await AddPlaceAsync(category.Id, "Bansko", "Bulgaria", 41.84, 23.49);

            var result = await service.GetAllAsync(null, null, 1, DestinationSorting.Nearest, SofiaLatitude, SofiaLongitude);

            var distance = Assert.Single(result.Destinations).DistanceKm;
            Assert.NotNull(distance);
            Assert.InRange(distance.Value, 90, 105);
            Assert.Equal(SofiaLatitude, result.Latitude);
            Assert.Equal(SofiaLongitude, result.Longitude);
        }

        [Fact]
        public async Task GetAllAsync_Nearest_PutsPlacesWithoutCoordinatesLast()
        {
            var category = await AddCategoryAsync(dbContext, "Mixed");
            await AddDestinationAsync(dbContext, category.Id, "Atlantis", "Unknown");
            await AddPlaceAsync(category.Id, "Rome", "Italy", 41.90, 12.50);

            var result = await service.GetAllAsync(null, null, 1, DestinationSorting.Nearest, SofiaLatitude, SofiaLongitude);

            Assert.Equal(new[] { "Rome", "Atlantis" }, result.Destinations.Select(d => d.Name));
            Assert.Null(result.Destinations.Last().DistanceKm);
        }

        [Fact]
        public async Task GetAllAsync_NearestWithoutLocation_FallsBackToNames()
        {
            var category = await AddCategoryAsync(dbContext, "Mixed");
            await AddPlaceAsync(category.Id, "Rome", "Italy", 41.90, 12.50);
            await AddPlaceAsync(category.Id, "Bansko", "Bulgaria", 41.84, 23.49);

            var result = await service.GetAllAsync(null, null, 1, DestinationSorting.Nearest);

            Assert.Equal(DestinationSorting.NameAsc, result.Sorting);
            Assert.Equal(new[] { "Bansko", "Rome" }, result.Destinations.Select(d => d.Name));
            Assert.All(result.Destinations, d => Assert.Null(d.DistanceKm));
        }

        [Theory]
        [InlineData(91, 23.32)]
        [InlineData(-91, 23.32)]
        [InlineData(42.70, 181)]
        [InlineData(42.70, -181)]
        public async Task GetAllAsync_InvalidLocation_IsIgnored(double latitude, double longitude)
        {
            var category = await AddCategoryAsync(dbContext, "Mixed");
            await AddPlaceAsync(category.Id, "Rome", "Italy", 41.90, 12.50);

            var result = await service.GetAllAsync(null, null, 1, DestinationSorting.Nearest, latitude, longitude);

            Assert.Equal(DestinationSorting.NameAsc, result.Sorting);
            Assert.Null(result.Latitude);
            Assert.Null(result.Longitude);
        }

        [Fact]
        public async Task GetAllAsync_OtherSorting_DoesNotShowDistances()
        {
            var category = await AddCategoryAsync(dbContext, "Mixed");
            await AddPlaceAsync(category.Id, "Rome", "Italy", 41.90, 12.50);

            var result = await service.GetAllAsync(null, null, 1, DestinationSorting.NameAsc, SofiaLatitude, SofiaLongitude);

            Assert.Null(Assert.Single(result.Destinations).DistanceKm);
        }

        [Fact]
        public async Task GetAllAsync_Nearest_KeepsTheFilters()
        {
            var beaches = await AddCategoryAsync(dbContext, "Beaches");
            var mountains = await AddCategoryAsync(dbContext, "Mountains");
            await AddPlaceAsync(beaches.Id, "Sozopol", "Bulgaria", 42.42, 27.70);
            await AddPlaceAsync(mountains.Id, "Bansko", "Bulgaria", 41.84, 23.49);
            await AddPlaceAsync(mountains.Id, "Zermatt", "Switzerland", 46.02, 7.75);

            var result = await service.GetAllAsync(null, mountains.Id, 1, DestinationSorting.Nearest, SofiaLatitude, SofiaLongitude);

            Assert.Equal(2, result.TotalCount);
            Assert.Equal(new[] { "Bansko", "Zermatt" }, result.Destinations.Select(d => d.Name));
        }

        [Fact]
        public async Task GetAllAsync_Nearest_PagesThroughTheSortedList()
        {
            var category = await AddCategoryAsync(dbContext, "Mixed");

            for (int i = 0; i <= PagingConstants.DestinationsPerPage; i++)
            {
                await AddPlaceAsync(category.Id, $"Place {i:00}", "Bulgaria", SofiaLatitude + i, SofiaLongitude);
            }

            var secondPage = await service.GetAllAsync(null, null, 2, DestinationSorting.Nearest, SofiaLatitude, SofiaLongitude);

            Assert.Equal(2, secondPage.TotalPages);
            Assert.Equal($"Place {PagingConstants.DestinationsPerPage:00}", Assert.Single(secondPage.Destinations).Name);
        }

        [Fact]
        public void Kilometers_SamePoint_IsZero()
        {
            Assert.Equal(0, GeoDistance.Kilometers(SofiaLatitude, SofiaLongitude, SofiaLatitude, SofiaLongitude), 6);
        }

        [Fact]
        public void Kilometers_SofiaToPlovdiv_IsAbout130()
        {
            double distance = GeoDistance.Kilometers(SofiaLatitude, SofiaLongitude, 42.14, 24.75);

            Assert.InRange(distance, 125, 140);
        }

        [Fact]
        public void Kilometers_IsTheSameInBothDirections()
        {
            double there = GeoDistance.Kilometers(SofiaLatitude, SofiaLongitude, 41.90, 12.50);
            double back = GeoDistance.Kilometers(41.90, 12.50, SofiaLatitude, SofiaLongitude);

            Assert.Equal(there, back, 6);
        }

        private async Task AddPlaceAsync(int categoryId, string name, string country, double latitude, double longitude)
        {
            var destination = await AddDestinationAsync(dbContext, categoryId, name, country);
            destination.Latitude = latitude;
            destination.Longitude = longitude;
            await dbContext.SaveChangesAsync();
        }
    }
}
