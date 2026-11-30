using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Voyage.Data;
using Voyage.Data.Models;
using Voyage.Services.Results;
using Voyage.Services.Tests.Infrastructure;
using Xunit;

using static Voyage.Services.Tests.Infrastructure.TestData;

namespace Voyage.Services.Tests
{
    public class ReviewLikeServiceTests : IDisposable
    {
        private readonly ApplicationDbContext dbContext;
        private readonly ReviewLikeService service;

        public ReviewLikeServiceTests()
        {
            dbContext = TestDbContextFactory.Create();
            service = new ReviewLikeService(dbContext);
        }

        public void Dispose()
        {
            dbContext.Dispose();
        }

        [Fact]
        public async Task ToggleAsync_FirstTime_LikesTheReview()
        {
            var (review, _, reader) = await SeedReviewAsync();

            var result = await service.ToggleAsync(review.Id, reader.Id);

            Assert.Equal(ReviewLikeResult.Success, result.Result);
            Assert.True(result.IsLiked);
            Assert.Equal(1, result.Count);
            Assert.Equal(review.DestinationId, result.DestinationId);
            Assert.True(await dbContext.ReviewLikes.AnyAsync(l => l.ReviewId == review.Id && l.UserId == reader.Id));
        }

        [Fact]
        public async Task ToggleAsync_SecondTime_RemovesTheLike()
        {
            var (review, _, reader) = await SeedReviewAsync();
            await service.ToggleAsync(review.Id, reader.Id);

            var result = await service.ToggleAsync(review.Id, reader.Id);

            Assert.Equal(ReviewLikeResult.Success, result.Result);
            Assert.False(result.IsLiked);
            Assert.Equal(0, result.Count);
            Assert.False(await dbContext.ReviewLikes.AnyAsync());
        }

        [Fact]
        public async Task ToggleAsync_CountsTheLikesOfAllUsers()
        {
            var (review, _, reader) = await SeedReviewAsync();
            var other = await AddUserAsync(dbContext, "other@voyage.test");
            await service.ToggleAsync(review.Id, reader.Id);

            var result = await service.ToggleAsync(review.Id, other.Id);

            Assert.True(result.IsLiked);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task ToggleAsync_OwnReview_DoesNotLikeIt()
        {
            var (review, author, _) = await SeedReviewAsync();

            var result = await service.ToggleAsync(review.Id, author.Id);

            Assert.Equal(ReviewLikeResult.OwnReview, result.Result);
            Assert.False(result.IsLiked);
            Assert.Equal(0, result.Count);
            Assert.Equal(review.DestinationId, result.DestinationId);
            Assert.False(await dbContext.ReviewLikes.AnyAsync());
        }

        [Fact]
        public async Task ToggleAsync_MissingReview_ReturnsNotFound()
        {
            var reader = await AddUserAsync(dbContext, "reader@voyage.test");

            var result = await service.ToggleAsync(999, reader.Id);

            Assert.Equal(ReviewLikeResult.ReviewNotFound, result.Result);
        }

        [Fact]
        public async Task ToggleAsync_HiddenReview_ReturnsNotFound()
        {
            var (review, _, reader) = await SeedReviewAsync();
            review.IsHidden = true;
            await dbContext.SaveChangesAsync();

            var result = await service.ToggleAsync(review.Id, reader.Id);

            Assert.Equal(ReviewLikeResult.ReviewNotFound, result.Result);
            Assert.False(await dbContext.ReviewLikes.AnyAsync());
        }

        [Fact]
        public async Task ToggleAsync_DeletedReview_ReturnsNotFound()
        {
            var (review, _, reader) = await SeedReviewAsync();
            review.IsDeleted = true;
            await dbContext.SaveChangesAsync();

            var result = await service.ToggleAsync(review.Id, reader.Id);

            Assert.Equal(ReviewLikeResult.ReviewNotFound, result.Result);
        }

        [Fact]
        public async Task ToggleAsync_ReviewOfDeletedDestination_ReturnsNotFound()
        {
            var (review, _, reader) = await SeedReviewAsync();
            var destination = await dbContext.Destinations.SingleAsync(d => d.Id == review.DestinationId);
            destination.IsDeleted = true;
            await dbContext.SaveChangesAsync();

            var result = await service.ToggleAsync(review.Id, reader.Id);

            Assert.Equal(ReviewLikeResult.ReviewNotFound, result.Result);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ToggleAsync_MissingUser_Throws(string userId)
        {
            await Assert.ThrowsAsync<ArgumentException>(() => service.ToggleAsync(1, userId));
        }

        [Fact]
        public async Task GetForDestinationAsync_ShowsTheLikesAndWhetherIHaveLiked()
        {
            var (review, _, reader) = await SeedReviewAsync();
            var other = await AddUserAsync(dbContext, "other@voyage.test");
            await service.ToggleAsync(review.Id, reader.Id);
            await service.ToggleAsync(review.Id, other.Id);
            var reviewService = new ReviewService(dbContext);

            var mine = (await reviewService.GetForDestinationAsync(review.DestinationId, reader.Id, false)).Single();
            var anonymous = (await reviewService.GetForDestinationAsync(review.DestinationId, null, false)).Single();

            Assert.Equal(2, mine.LikesCount);
            Assert.True(mine.IsLiked);
            Assert.Equal(2, anonymous.LikesCount);
            Assert.False(anonymous.IsLiked);
        }

        [Fact]
        public async Task GetForDestinationAsync_ReviewWithoutLikes_HasZeroLikes()
        {
            var (review, _, reader) = await SeedReviewAsync();
            var reviewService = new ReviewService(dbContext);

            var result = (await reviewService.GetForDestinationAsync(review.DestinationId, reader.Id, false)).Single();

            Assert.Equal(0, result.LikesCount);
            Assert.False(result.IsLiked);
        }

        private async Task<(Review Review, IdentityUser Author, IdentityUser Reader)> SeedReviewAsync()
        {
            var author = await AddUserAsync(dbContext, "author@voyage.test");
            var reader = await AddUserAsync(dbContext, "reader@voyage.test");
            var category = await AddCategoryAsync(dbContext, "City Break");
            var destination = await AddDestinationAsync(dbContext, category.Id, "Rome", "Italy");

            var review = new Review
            {
                DestinationId = destination.Id,
                AuthorId = author.Id,
                Rating = 5,
                Comment = "Wonderful food and long walks.",
                CreatedOn = DateTime.UtcNow
            };

            dbContext.Reviews.Add(review);
            await dbContext.SaveChangesAsync();

            return (review, author, reader);
        }
    }
}
