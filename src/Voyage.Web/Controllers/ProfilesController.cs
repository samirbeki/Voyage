using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Voyage.Services.Contracts;

namespace Voyage.Web.Controllers
{
    public class ProfilesController : BaseController
    {
        private readonly IProfileService profileService;

        public ProfilesController(IProfileService profileService)
        {
            this.profileService = profileService;
        }

        [AllowAnonymous]
        [HttpGet("/profile/{id}")]
        public async Task<IActionResult> Index(string id)
        {
            string? viewerId = User.Identity?.IsAuthenticated == true
                ? GetUserId()
                : null;

            var model = await profileService.GetAsync(id, viewerId);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [Authorize]
        [HttpGet("/profile")]
        public IActionResult Mine()
        {
            return RedirectToAction(nameof(Index), new { id = GetUserId() });
        }
    }
}
