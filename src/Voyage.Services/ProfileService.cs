using Microsoft.EntityFrameworkCore;
using Voyage.Common.Constants;
using Voyage.Data;
using Voyage.Services.Contracts;
using Voyage.Web.ViewModels.Profiles;

namespace Voyage.Services
{
    public class ProfileService : IProfileService
    {
        private readonly ApplicationDbContext dbContext;

        public ProfileService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<PublicProfileViewModel?> GetAsync(string userId, string? viewerId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return null;
            }

            var userName = await dbContext.Users
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => u.UserName)
                .FirstOrDefaultAsync();

            if (userName == null)
            {
                return null;
            }

            var expertRoleId = await dbContext.Roles
                .Where(r => r.Name == RoleConstants.TravelExpert)
                .Select(r => r.Id)
                .FirstOrDefaultAsync();

            bool isTravelExpert = expertRoleId != null && await dbContext.UserRoles
                .AnyAsync(ur => ur.UserId == userId && ur.RoleId == expertRoleId);

            var reviews = await dbContext.Reviews
                .AsNoTracking()
                .Where(r => r.AuthorId == userId && !r.IsHidden && !r.Destination.IsDeleted)
                .OrderByDescending(r => r.CreatedOn)
                .Select(r => new ProfileReviewViewModel
                {
                    Id = r.Id,
                    DestinationId = r.DestinationId,
                    DestinationName = r.Destination.Name,
                    Country = r.Destination.Country,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedOn = r.CreatedOn,
                    IsEdited = r.ModifiedOn != null,
                    LikesCount = r.Likes.Count
                })
                .ToListAsync();

            var tips = isTravelExpert
                ? await dbContext.ExpertTips
                    .AsNoTracking()
                    .Where(t => t.AuthorId == userId)
                    .OrderByDescending(t => t.CreatedOn)
                    .Select(t => new ProfileTipViewModel
                    {
                        Id = t.Id,
                        DestinationId = t.DestinationId,
                        DestinationName = t.Destination.Name,
                        Content = t.Content,
                        CreatedOn = t.CreatedOn
                    })
                    .ToListAsync()
                : new List<ProfileTipViewModel>();

            return new PublicProfileViewModel
            {
                Id = userId,
                DisplayName = ToDisplayName(userName),
                IsTravelExpert = isTravelExpert,
                IsMine = viewerId != null && viewerId == userId,
                ReviewsCount = reviews.Count,
                AverageRating = reviews.Count == 0
                    ? 0
                    : Math.Round(reviews.Average(r => r.Rating), 1, MidpointRounding.AwayFromZero),
                LikesReceived = reviews.Sum(r => r.LikesCount),
                CountriesCount = reviews
                    .Select(r => r.Country)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count(),
                Reviews = reviews,
                ExpertTips = tips
            };
        }

        private static string ToDisplayName(string userName)
        {
            int atIndex = userName.IndexOf('@');

            return atIndex > 0 ? userName[..atIndex] : userName;
        }
    }
}
