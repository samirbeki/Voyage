using Voyage.Web.ViewModels.Profiles;

namespace Voyage.Services.Contracts
{
    public interface IProfileService
    {
        Task<PublicProfileViewModel?> GetAsync(string userId, string? viewerId);
    }
}
