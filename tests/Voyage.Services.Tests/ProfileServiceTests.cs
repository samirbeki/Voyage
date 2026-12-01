using Microsoft.AspNetCore.Identity;
using Voyage.Common.Constants;
using Voyage.Data;
using Voyage.Data.Models;
using Voyage.Services.Tests.Infrastructure;
using Xunit;

using static Voyage.Services.Tests.Infrastructure.TestData;

namespace Voyage.Services.Tests
{
    public class ProfileServiceTests : IDisposable
    {
        private readonly ApplicationDbContext dbContext;
        private readonly ProfileService service;

        public ProfileServiceTests()
        {
            dbContext = TestDbContextFactory.Create();
            service = new ProfileService(dbContext);
        }

        public void Dispose()
        {
            dbContext.Dispose();
        }

        [Fact]
        public async Task GetAsync_MissingUser_ReturnsNull()
        {
            Assert.Null(await service.GetAsync("missing", null));
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        public async Task GetAsync_EmptyId_ReturnsNull(string userId)
        {
            Assert.Null(await service.GetAsync(userId, null));
        }

        [Fact]
        public async Task GetAsync_HidesTheEmailPartOfTheName()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");

            var result = await service.GetAsync(user.Id, null);

            Assert.NotNull(result);
            Assert.Equal("maria", result.DisplayName);
            Assert.Equal(user.Id, result.Id);
        }

        [Fact]
        public async Task GetAsync_UserWithoutReviews_HasEmptyStatistics()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");

            var result = await service.GetAsync(user.Id, null);

            Assert.NotNull(result);
            Assert.Equal(0, result.ReviewsCount);
            Assert.Equal(0.0, result.AverageRating);
            Assert.Equal(0, result.LikesReceived);
            Assert.Equal(0, result.CountriesCount);
            Assert.Empty(result.Reviews);
            Assert.Empty(result.ExpertTips);
            Assert.False(result.IsTravelExpert);
        }

        [Fact]
        public async Task GetAsync_CountsTheVisibleReviews()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var (rome, paris, florence) = await AddDestinationsAsync();
            await AddReviewAsync(dbContext, user.Id, rome.Id, 5);
            await AddReviewAsync(dbContext, user.Id, paris.Id, 4);
            await AddReviewAsync(dbContext, user.Id, florence.Id, 4);

            var result = await service.GetAsync(user.Id, null);

            Assert.NotNull(result);
            Assert.Equal(3, result.ReviewsCount);
            Assert.Equal(4.3, result.AverageRating);
            Assert.Equal(2, result.CountriesCount);
        }

        [Fact]
        public async Task GetAsync_SkipsHiddenAndDeletedReviews()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var (rome, paris, florence) = await AddDestinationsAsync();
            await AddReviewAsync(dbContext, user.Id, rome.Id, 5);
            await AddReviewAsync(dbContext, user.Id, paris.Id, 1, isHidden: true);
            await AddReviewAsync(dbContext, user.Id, florence.Id, 1, isDeleted: true);

            var result = await service.GetAsync(user.Id, null);

            Assert.NotNull(result);
            Assert.Equal(1, result.ReviewsCount);
            Assert.Equal(5.0, result.AverageRating);
            Assert.Equal("Rome", Assert.Single(result.Reviews).DestinationName);
        }

        [Fact]
        public async Task GetAsync_SkipsReviewsOfDeletedDestinations()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var category = await AddCategoryAsync(dbContext, "Culture");
            var closed = await AddDestinationAsync(dbContext, category.Id, "Closed", "Italy", isDeleted: true);
            await AddReviewAsync(dbContext, user.Id, closed.Id, 5);

            var result = await service.GetAsync(user.Id, null);

            Assert.NotNull(result);
            Assert.Equal(0, result.ReviewsCount);
        }

        [Fact]
        public async Task GetAsync_ShowsTheNewestReviewsFirst()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var (rome, paris, _) = await AddDestinationsAsync();
            var older = await AddReviewAsync(dbContext, user.Id, rome.Id, 5);
            older.CreatedOn = DateTime.UtcNow.AddDays(-10);
            await AddReviewAsync(dbContext, user.Id, paris.Id, 4);
            await dbContext.SaveChangesAsync();

            var result = await service.GetAsync(user.Id, null);

            Assert.NotNull(result);
            Assert.Equal(new[] { "Paris", "Rome" }, result.Reviews.Select(r => r.DestinationName));
            Assert.Equal(new[] { "France", "Italy" }, result.Reviews.Select(r => r.Country));
        }

        [Fact]
        public async Task GetAsync_SumsTheLikesOfAllReviews()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var reader = await AddUserAsync(dbContext, "reader@voyage.test");
            var other = await AddUserAsync(dbContext, "other@voyage.test");
            var (rome, paris, _) = await AddDestinationsAsync();
            var first = await AddReviewAsync(dbContext, user.Id, rome.Id, 5);
            var second = await AddReviewAsync(dbContext, user.Id, paris.Id, 4);
            AddLike(first.Id, reader.Id);
            AddLike(first.Id, other.Id);
            AddLike(second.Id, reader.Id);
            await dbContext.SaveChangesAsync();

            var result = await service.GetAsync(user.Id, null);

            Assert.NotNull(result);
            Assert.Equal(3, result.LikesReceived);
            Assert.Equal(2, result.Reviews.Single(r => r.Id == first.Id).LikesCount);
        }

        [Fact]
        public async Task GetAsync_TravelExpert_ShowsTheBadgeAndTheTips()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var (rome, _, _) = await AddDestinationsAsync();
            await MakeExpertAsync(user);
            dbContext.ExpertTips.Add(new ExpertTip
            {
                AuthorId = user.Id,
                DestinationId = rome.Id,
                Content = "Visit the Colosseum early in the morning.",
                CreatedOn = DateTime.UtcNow
            });
            await dbContext.SaveChangesAsync();

            var result = await service.GetAsync(user.Id, null);

            Assert.NotNull(result);
            Assert.True(result.IsTravelExpert);
            var tip = Assert.Single(result.ExpertTips);
            Assert.Equal("Rome", tip.DestinationName);
            Assert.Equal("Visit the Colosseum early in the morning.", tip.Content);
        }

        [Fact]
        public async Task GetAsync_FormerExpert_DoesNotShowTheTips()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var (rome, _, _) = await AddDestinationsAsync();
            dbContext.ExpertTips.Add(new ExpertTip
            {
                AuthorId = user.Id,
                DestinationId = rome.Id,
                Content = "Visit the Colosseum early in the morning.",
                CreatedOn = DateTime.UtcNow
            });
            await dbContext.SaveChangesAsync();

            var result = await service.GetAsync(user.Id, null);

            Assert.NotNull(result);
            Assert.False(result.IsTravelExpert);
            Assert.Empty(result.ExpertTips);
        }

        [Fact]
        public async Task GetAsync_OwnProfile_IsMarkedAsMine()
        {
            var user = await AddUserAsync(dbContext, "maria@voyage.test");
            var visitor = await AddUserAsync(dbContext, "visitor@voyage.test");

            var own = await service.GetAsync(user.Id, user.Id);
            var visited = await service.GetAsync(user.Id, visitor.Id);
            var anonymous = await service.GetAsync(user.Id, null);

            Assert.True(own!.IsMine);
            Assert.False(visited!.IsMine);
            Assert.False(anonymous!.IsMine);
        }

        private async Task<(Destination Rome, Destination Paris, Destination Florence)> AddDestinationsAsync()
        {
            var category = await AddCategoryAsync(dbContext, "Culture");
            var rome = await AddDestinationAsync(dbContext, category.Id, "Rome", "Italy");
            var paris = await AddDestinationAsync(dbContext, category.Id, "Paris", "France");
            var florence = await AddDestinationAsync(dbContext, category.Id, "Florence", "Italy");

            return (rome, paris, florence);
        }

        private void AddLike(int reviewId, string userId)
        {
            dbContext.ReviewLikes.Add(new ReviewLike
            {
                ReviewId = reviewId,
                UserId = userId,
                LikedOn = DateTime.UtcNow
            });
        }

        private async Task MakeExpertAsync(IdentityUser user)
        {
            var role = new IdentityRole(RoleConstants.TravelExpert);
            dbContext.Roles.Add(role);
            dbContext.UserRoles.Add(new IdentityUserRole<string> { UserId = user.Id, RoleId = role.Id });
            await dbContext.SaveChangesAsync();
        }
    }
}
