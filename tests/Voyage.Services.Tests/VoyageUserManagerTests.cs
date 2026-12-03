using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Voyage.Data;
using Voyage.Data.Identity;
using Voyage.Data.Models;
using Voyage.Data.Models.Enums;
using Voyage.Services.Tests.Infrastructure;
using Xunit;

using static Voyage.Services.Tests.Infrastructure.TestData;

namespace Voyage.Services.Tests
{
    public class VoyageUserManagerTests : IDisposable
    {
        private readonly SqliteTestDatabase database;
        private readonly ApplicationDbContext dbContext;
        private readonly VoyageUserManager userManager;

        public VoyageUserManagerTests()
        {
            database = new SqliteTestDatabase();
            dbContext = database.DbContext;
            userManager = new VoyageUserManager(
                new UserStore<IdentityUser>(dbContext),
                Options.Create(new IdentityOptions()),
                new PasswordHasher<IdentityUser>(),
                Array.Empty<IUserValidator<IdentityUser>>(),
                Array.Empty<IPasswordValidator<IdentityUser>>(),
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                null!,
                NullLogger<UserManager<IdentityUser>>.Instance,
                dbContext);
        }

        public void Dispose()
        {
            userManager.Dispose();
            database.Dispose();
        }

        [Fact]
        public async Task DeleteAsync_UserWithContent_RemovesTheUserAndTheirContent()
        {
            var user = await AddUserAsync(dbContext, "leaving@voyage.test");
            var other = await AddUserAsync(dbContext, "staying@voyage.test");
            var category = await AddCategoryAsync(dbContext, "Test category");
            var destination = await AddDestinationAsync(dbContext, category.Id, "Test town");
            var trip = await AddTripAsync(dbContext, user.Id, "Leaving trip", 10, 2, 500m, destination.Id);
            var ownReview = await AddReviewAsync(dbContext, user.Id, destination.Id, 5);
            var otherReview = await AddReviewAsync(dbContext, other.Id, destination.Id, 4);

            dbContext.Expenses.Add(new Expense
            {
                TripId = trip.Id,
                Title = "Hotel",
                Amount = 100m,
                Category = ExpenseCategory.Accommodation,
                Date = trip.StartDate
            });
            dbContext.PackingItems.Add(new PackingItem
            {
                TripId = trip.Id,
                Name = "Passport",
                Quantity = 1,
                Category = PackingCategory.Documents,
                CreatedOn = DateTime.UtcNow
            });
            dbContext.Favorites.Add(new Favorite { UserId = user.Id, DestinationId = destination.Id, AddedOn = DateTime.UtcNow });
            dbContext.ExpertTips.Add(new ExpertTip { AuthorId = user.Id, DestinationId = destination.Id, Content = "Go early in the morning.", CreatedOn = DateTime.UtcNow });
            dbContext.ReviewLikes.Add(new ReviewLike { UserId = user.Id, ReviewId = otherReview.Id });
            dbContext.ReviewLikes.Add(new ReviewLike { UserId = other.Id, ReviewId = ownReview.Id });
            dbContext.ReviewComments.Add(new ReviewComment { AuthorId = user.Id, ReviewId = otherReview.Id, Content = "Agreed!", CreatedOn = DateTime.UtcNow });
            dbContext.ReviewComments.Add(new ReviewComment { AuthorId = user.Id, ReviewId = otherReview.Id, Content = "Old one", CreatedOn = DateTime.UtcNow, IsDeleted = true });
            dbContext.ReviewComments.Add(new ReviewComment { AuthorId = other.Id, ReviewId = ownReview.Id, Content = "Thanks!", CreatedOn = DateTime.UtcNow });
            await dbContext.SaveChangesAsync();
            dbContext.ChangeTracker.Clear();

            var result = await userManager.DeleteAsync((await dbContext.Users.FindAsync(user.Id))!);

            Assert.True(result.Succeeded);
            Assert.False(await dbContext.Users.AnyAsync(u => u.Id == user.Id));
            Assert.False(await dbContext.Trips.AnyAsync());
            Assert.False(await dbContext.Expenses.AnyAsync());
            Assert.False(await dbContext.PackingItems.AnyAsync());
            Assert.False(await dbContext.Favorites.AnyAsync());
            Assert.False(await dbContext.ExpertTips.AnyAsync());
            Assert.False(await dbContext.ReviewLikes.IgnoreQueryFilters().AnyAsync());
            Assert.False(await dbContext.ReviewComments.IgnoreQueryFilters().AnyAsync());
            Assert.Equal(otherReview.Id, Assert.Single(await dbContext.Reviews.IgnoreQueryFilters().ToListAsync()).Id);
            Assert.True(await dbContext.Users.AnyAsync(u => u.Id == other.Id));
        }

        [Fact]
        public async Task DeleteAsync_UserWithoutContent_RemovesTheUser()
        {
            var user = await AddUserAsync(dbContext, "empty@voyage.test");
            dbContext.ChangeTracker.Clear();

            var result = await userManager.DeleteAsync((await dbContext.Users.FindAsync(user.Id))!);

            Assert.True(result.Succeeded);
            Assert.False(await dbContext.Users.AnyAsync());
        }
    }
}
