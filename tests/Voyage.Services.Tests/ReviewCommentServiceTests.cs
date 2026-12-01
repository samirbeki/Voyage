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
    public class ReviewCommentServiceTests : IDisposable
    {
        private readonly ApplicationDbContext dbContext;
        private readonly ReviewCommentService service;

        public ReviewCommentServiceTests()
        {
            dbContext = TestDbContextFactory.Create();
            service = new ReviewCommentService(dbContext);
        }

        public void Dispose()
        {
            dbContext.Dispose();
        }

        [Fact]
        public async Task AddAsync_ValidComment_SavesItTrimmed()
        {
            var (review, _, reader) = await SeedReviewAsync();

            var result = await service.AddAsync(review.Id, "  Thanks for the tip!  ", reader.Id);

            Assert.Equal(ReviewCommentResult.Success, result.Result);
            Assert.Equal(review.Id, result.ReviewId);
            Assert.Equal(review.DestinationId, result.DestinationId);
            var comment = await dbContext.ReviewComments.SingleAsync();
            Assert.Equal("Thanks for the tip!", comment.Content);
            Assert.Equal(reader.Id, comment.AuthorId);
            Assert.Null(comment.ModifiedOn);
        }

        [Fact]
        public async Task AddAsync_AuthorOfTheReview_CanReply()
        {
            var (review, author, _) = await SeedReviewAsync();

            var result = await service.AddAsync(review.Id, "Glad it helped.", author.Id);

            Assert.Equal(ReviewCommentResult.Success, result.Result);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("a")]
        public async Task AddAsync_TooShort_IsInvalid(string content)
        {
            var (review, _, reader) = await SeedReviewAsync();

            var result = await service.AddAsync(review.Id, content, reader.Id);

            Assert.Equal(ReviewCommentResult.Invalid, result.Result);
            Assert.Equal(review.DestinationId, result.DestinationId);
            Assert.False(await dbContext.ReviewComments.AnyAsync());
        }

        [Fact]
        public async Task AddAsync_TooLong_IsInvalid()
        {
            var (review, _, reader) = await SeedReviewAsync();

            var result = await service.AddAsync(review.Id, new string('a', 501), reader.Id);

            Assert.Equal(ReviewCommentResult.Invalid, result.Result);
            Assert.False(await dbContext.ReviewComments.AnyAsync());
        }

        [Fact]
        public async Task AddAsync_HiddenReview_ReturnsNotFound()
        {
            var (review, _, reader) = await SeedReviewAsync();
            review.IsHidden = true;
            await dbContext.SaveChangesAsync();

            var result = await service.AddAsync(review.Id, "Nice review.", reader.Id);

            Assert.Equal(ReviewCommentResult.NotFound, result.Result);
            Assert.False(await dbContext.ReviewComments.AnyAsync());
        }

        [Fact]
        public async Task AddAsync_MissingReview_ReturnsNotFound()
        {
            var reader = await AddUserAsync(dbContext, "reader@voyage.test");

            var result = await service.AddAsync(999, "Nice review.", reader.Id);

            Assert.Equal(ReviewCommentResult.NotFound, result.Result);
        }

        [Fact]
        public async Task AddAsync_ReviewOfDeletedDestination_ReturnsNotFound()
        {
            var (review, _, reader) = await SeedReviewAsync();
            var destination = await dbContext.Destinations.SingleAsync(d => d.Id == review.DestinationId);
            destination.IsDeleted = true;
            await dbContext.SaveChangesAsync();

            var result = await service.AddAsync(review.Id, "Nice review.", reader.Id);

            Assert.Equal(ReviewCommentResult.NotFound, result.Result);
        }

        [Fact]
        public async Task GetForEditAsync_OwnComment_ReturnsIt()
        {
            var (review, _, reader) = await SeedReviewAsync();
            var comment = await AddCommentAsync(review.Id, reader.Id, "Thanks for the tip!");

            var result = await service.GetForEditAsync(comment.Id, reader.Id);

            Assert.NotNull(result);
            Assert.Equal("Thanks for the tip!", result.Content);
            Assert.Equal(review.Id, result.ReviewId);
            Assert.Equal(review.DestinationId, result.DestinationId);
            Assert.Equal("Rome", result.DestinationName);
            Assert.Equal("author", result.ReviewAuthorName);
        }

        [Fact]
        public async Task GetForEditAsync_CommentOfAnotherUser_ReturnsNull()
        {
            var (review, author, reader) = await SeedReviewAsync();
            var comment = await AddCommentAsync(review.Id, reader.Id, "Thanks for the tip!");

            Assert.Null(await service.GetForEditAsync(comment.Id, author.Id));
        }

        [Fact]
        public async Task EditAsync_OwnComment_UpdatesIt()
        {
            var (review, _, reader) = await SeedReviewAsync();
            var comment = await AddCommentAsync(review.Id, reader.Id, "Thanks for the tip!");

            var result = await service.EditAsync(comment.Id, " Thanks, very useful! ", reader.Id);

            Assert.Equal(ReviewCommentResult.Success, result.Result);
            var saved = await dbContext.ReviewComments.AsNoTracking().SingleAsync();
            Assert.Equal("Thanks, very useful!", saved.Content);
            Assert.NotNull(saved.ModifiedOn);
        }

        [Fact]
        public async Task EditAsync_SameContent_DoesNotMarkAsEdited()
        {
            var (review, _, reader) = await SeedReviewAsync();
            var comment = await AddCommentAsync(review.Id, reader.Id, "Thanks for the tip!");

            var result = await service.EditAsync(comment.Id, "Thanks for the tip!", reader.Id);

            Assert.Equal(ReviewCommentResult.Success, result.Result);
            Assert.Null((await dbContext.ReviewComments.AsNoTracking().SingleAsync()).ModifiedOn);
        }

        [Fact]
        public async Task EditAsync_CommentOfAnotherUser_IsForbidden()
        {
            var (review, author, reader) = await SeedReviewAsync();
            var comment = await AddCommentAsync(review.Id, reader.Id, "Thanks for the tip!");

            var result = await service.EditAsync(comment.Id, "Changed by someone else.", author.Id);

            Assert.Equal(ReviewCommentResult.Forbidden, result.Result);
            Assert.Equal("Thanks for the tip!", (await dbContext.ReviewComments.AsNoTracking().SingleAsync()).Content);
        }

        [Fact]
        public async Task EditAsync_TooShort_IsInvalid()
        {
            var (review, _, reader) = await SeedReviewAsync();
            var comment = await AddCommentAsync(review.Id, reader.Id, "Thanks for the tip!");

            var result = await service.EditAsync(comment.Id, " ", reader.Id);

            Assert.Equal(ReviewCommentResult.Invalid, result.Result);
            Assert.Equal("Thanks for the tip!", (await dbContext.ReviewComments.AsNoTracking().SingleAsync()).Content);
        }

        [Fact]
        public async Task EditAsync_MissingComment_ReturnsNotFound()
        {
            var reader = await AddUserAsync(dbContext, "reader@voyage.test");

            var result = await service.EditAsync(999, "Thanks for the tip!", reader.Id);

            Assert.Equal(ReviewCommentResult.NotFound, result.Result);
        }

        [Fact]
        public async Task DeleteAsync_OwnComment_HidesIt()
        {
            var (review, _, reader) = await SeedReviewAsync();
            var comment = await AddCommentAsync(review.Id, reader.Id, "Thanks for the tip!");

            var result = await service.DeleteAsync(comment.Id, reader.Id, false);

            Assert.Equal(ReviewCommentResult.Success, result.Result);
            Assert.Equal(review.DestinationId, result.DestinationId);
            Assert.False(await dbContext.ReviewComments.AnyAsync());
            Assert.True((await dbContext.ReviewComments.IgnoreQueryFilters().SingleAsync()).IsDeleted);
        }

        [Fact]
        public async Task DeleteAsync_Moderator_CanDeleteAnyComment()
        {
            var (review, author, reader) = await SeedReviewAsync();
            var comment = await AddCommentAsync(review.Id, reader.Id, "Thanks for the tip!");

            var result = await service.DeleteAsync(comment.Id, author.Id, true);

            Assert.Equal(ReviewCommentResult.Success, result.Result);
            Assert.False(await dbContext.ReviewComments.AnyAsync());
        }

        [Fact]
        public async Task DeleteAsync_CommentOfAnotherUser_IsForbidden()
        {
            var (review, author, reader) = await SeedReviewAsync();
            var comment = await AddCommentAsync(review.Id, reader.Id, "Thanks for the tip!");

            var result = await service.DeleteAsync(comment.Id, author.Id, false);

            Assert.Equal(ReviewCommentResult.Forbidden, result.Result);
            Assert.True(await dbContext.ReviewComments.AnyAsync());
        }

        [Fact]
        public async Task DeleteAsync_DeletedComment_ReturnsNotFound()
        {
            var (review, _, reader) = await SeedReviewAsync();
            var comment = await AddCommentAsync(review.Id, reader.Id, "Thanks for the tip!");
            await service.DeleteAsync(comment.Id, reader.Id, false);

            var result = await service.DeleteAsync(comment.Id, reader.Id, false);

            Assert.Equal(ReviewCommentResult.NotFound, result.Result);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        public async Task AddAsync_MissingUser_Throws(string userId)
        {
            await Assert.ThrowsAsync<ArgumentException>(() => service.AddAsync(1, "Nice review.", userId));
        }

        [Fact]
        public async Task GetForDestinationAsync_ShowsTheCommentsOldestFirst()
        {
            var (review, author, reader) = await SeedReviewAsync();
            var first = await AddCommentAsync(review.Id, reader.Id, "Thanks for the tip!");
            first.CreatedOn = DateTime.UtcNow.AddHours(-2);
            await AddCommentAsync(review.Id, author.Id, "Glad it helped.");
            var removed = await AddCommentAsync(review.Id, reader.Id, "Removed comment.");
            removed.IsDeleted = true;
            await dbContext.SaveChangesAsync();
            var reviewService = new ReviewService(dbContext);

            var result = (await reviewService.GetForDestinationAsync(review.DestinationId, reader.Id, false)).Single();

            Assert.Equal(new[] { "Thanks for the tip!", "Glad it helped." }, result.Comments.Select(c => c.Content));
            Assert.Equal(new[] { "reader", "author" }, result.Comments.Select(c => c.AuthorName));
            Assert.Equal(new[] { true, false }, result.Comments.Select(c => c.IsMine));
        }

        private async Task<ReviewComment> AddCommentAsync(int reviewId, string authorId, string content)
        {
            var comment = new ReviewComment
            {
                ReviewId = reviewId,
                AuthorId = authorId,
                Content = content,
                CreatedOn = DateTime.UtcNow
            };

            dbContext.ReviewComments.Add(comment);
            await dbContext.SaveChangesAsync();

            return comment;
        }

        private async Task<(Review Review, IdentityUser Author, IdentityUser Reader)> SeedReviewAsync()
        {
            var author = await AddUserAsync(dbContext, "author@voyage.test");
            var reader = await AddUserAsync(dbContext, "reader@voyage.test");
            var category = await AddCategoryAsync(dbContext, "City Break");
            var destination = await AddDestinationAsync(dbContext, category.Id, "Rome", "Italy");
            var review = await AddReviewAsync(dbContext, author.Id, destination.Id, 5);

            return (review, author, reader);
        }
    }
}
