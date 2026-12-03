using System.Text;
using Voyage.Data;
using Voyage.Data.Models;
using Voyage.Data.Models.Enums;
using Voyage.Services.Tests.Infrastructure;
using Xunit;

using static Voyage.Services.Tests.Infrastructure.TestData;

namespace Voyage.Services.Tests
{
    public class TripPdfServiceTests : IDisposable
    {
        private readonly ApplicationDbContext dbContext;
        private readonly TripPdfService service;

        public TripPdfServiceTests()
        {
            dbContext = TestDbContextFactory.Create();
            service = new TripPdfService(new TripService(dbContext), new PackingService(dbContext));
        }

        public void Dispose()
        {
            dbContext.Dispose();
        }

        [Fact]
        public async Task CreateAsync_OwnTrip_ReturnsPdfDocument()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var trip = await AddTripAsync(dbContext, user.Id, "Summer in Italy");

            var result = await service.CreateAsync(trip.Id, user.Id);

            Assert.NotNull(result);
            Assert.True(result.Content.Length > 0);
            Assert.Equal("%PDF", Encoding.ASCII.GetString(result.Content, 0, 4));
        }

        [Fact]
        public async Task CreateAsync_UsesTheTripTitleForTheFileName()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var trip = await AddTripAsync(dbContext, user.Id, "Summer in Italy");

            var result = await service.CreateAsync(trip.Id, user.Id);

            Assert.NotNull(result);
            Assert.Equal("summer-in-italy.pdf", result.FileName);
        }

        [Fact]
        public async Task CreateAsync_TripWithDestinationsExpensesAndPacking_ReturnsPdfDocument()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var category = await AddCategoryAsync(dbContext, "City Break");
            var rome = await AddDestinationAsync(dbContext, category.Id, "Rome", "Italy");
            var trip = await AddTripAsync(dbContext, user.Id, "Summer in Italy", 10, 5, 1200m, rome.Id);
            trip.Description = "A week of food, history and long walks.";
            dbContext.Expenses.Add(new Expense
            {
                TripId = trip.Id,
                Title = "Train to Rome",
                Amount = 45.50m,
                Category = ExpenseCategory.Transport,
                Date = trip.StartDate
            });
            dbContext.PackingItems.Add(new PackingItem
            {
                TripId = trip.Id,
                Name = "Passport",
                Quantity = 1,
                Category = PackingCategory.Documents,
                IsPacked = true,
                CreatedOn = DateTime.UtcNow
            });
            dbContext.PackingItems.Add(new PackingItem
            {
                TripId = trip.Id,
                Name = "T-shirt",
                Quantity = 4,
                Category = PackingCategory.Clothing,
                CreatedOn = DateTime.UtcNow
            });
            await dbContext.SaveChangesAsync();

            var result = await service.CreateAsync(trip.Id, user.Id);

            Assert.NotNull(result);
            Assert.Equal("%PDF", Encoding.ASCII.GetString(result.Content, 0, 4));
        }

        [Fact]
        public async Task CreateAsync_OverBudgetTrip_ReturnsPdfDocument()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var trip = await AddTripAsync(dbContext, user.Id, "Short trip", 10, 1, 50m);
            dbContext.Expenses.Add(new Expense
            {
                TripId = trip.Id,
                Title = "Hotel",
                Amount = 120m,
                Category = ExpenseCategory.Accommodation,
                Date = trip.StartDate
            });
            await dbContext.SaveChangesAsync();

            var result = await service.CreateAsync(trip.Id, user.Id);

            Assert.NotNull(result);
            Assert.Equal("%PDF", Encoding.ASCII.GetString(result.Content, 0, 4));
        }

        [Fact]
        public async Task CreateAsync_TextWithEmojiAndCyrillic_ReturnsPdfDocument()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var trip = await AddTripAsync(dbContext, user.Id, "🏖️ Лято в Гърция");
            trip.Description = "Плаж, слънце и море ☀️🌊";
            await dbContext.SaveChangesAsync();

            var result = await service.CreateAsync(trip.Id, user.Id);

            Assert.NotNull(result);
            Assert.Equal("%PDF", Encoding.ASCII.GetString(result.Content, 0, 4));
        }

        [Fact]
        public async Task CreateAsync_TripOfAnotherUser_ReturnsNull()
        {
            var owner = await AddUserAsync(dbContext, "maria@voyage.test");
            var stranger = await AddUserAsync(dbContext, "stranger@voyage.test");
            var trip = await AddTripAsync(dbContext, owner.Id);

            Assert.Null(await service.CreateAsync(trip.Id, stranger.Id));
        }

        [Fact]
        public async Task CreateAsync_MissingTrip_ReturnsNull()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");

            Assert.Null(await service.CreateAsync(999, user.Id));
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        public async Task CreateAsync_MissingUser_Throws(string userId)
        {
            await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(1, userId));
        }

        [Theory]
        [InlineData("Summer in Italy", "summer-in-italy.pdf")]
        [InlineData("  Rome & Florence!  ", "rome-florence.pdf")]
        [InlineData("Ski: Bansko 2027 - winter", "ski-bansko-2027-winter.pdf")]
        [InlineData("Лято в Италия", "trip.pdf")]
        [InlineData("", "trip.pdf")]
        public void CreateFileName_MakesASafeFileName(string title, string expected)
        {
            Assert.Equal(expected, TripPdfService.CreateFileName(title));
        }

        [Fact]
        public void CreateFileName_LongTitle_IsShortened()
        {
            var fileName = TripPdfService.CreateFileName(new string('a', 150));

            Assert.Equal(new string('a', 60) + ".pdf", fileName);
        }
    }
}
