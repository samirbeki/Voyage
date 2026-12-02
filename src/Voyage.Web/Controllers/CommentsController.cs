using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Voyage.Common.Constants;
using Voyage.Common.Constants.Validation;
using Voyage.Common.Messages;
using Voyage.Services.Contracts;
using Voyage.Services.Results;
using Voyage.Web.ViewModels.Reviews;

namespace Voyage.Web.Controllers
{
    [Authorize]
    public class CommentsController : BaseController
    {
        private readonly IReviewCommentService commentService;
        private readonly IReviewActivityNotifier activityNotifier;

        public CommentsController(
            IReviewCommentService commentService,
            IReviewActivityNotifier activityNotifier)
        {
            this.commentService = commentService;
            this.activityNotifier = activityNotifier;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("comments")]
        public async Task<IActionResult> Add(int reviewId, ReviewCommentFormModel model)
        {
            var result = await commentService.AddAsync(reviewId, model.Content, GetUserId());

            if (result.Result == ReviewCommentResult.NotFound)
            {
                return NotFound();
            }

            if (result.Result == ReviewCommentResult.Invalid)
            {
                TempData[TempDataKeys.ErrorMessage] = LengthError();
            }
            else
            {
                await activityNotifier.CommentsChangedAsync(result.DestinationId, result.ReviewId);
                TempData[TempDataKeys.SuccessMessage] = SuccessMessages.CommentAdded;
            }

            return RedirectToComments(result);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await commentService.GetForEditAsync(id, GetUserId());

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ReviewCommentFormModel model)
        {
            string userId = GetUserId();

            if (!ModelState.IsValid)
            {
                var editModel = await commentService.GetForEditAsync(id, userId);

                if (editModel == null)
                {
                    return NotFound();
                }

                editModel.Content = model.Content;

                return View(editModel);
            }

            var result = await commentService.EditAsync(id, model.Content, userId);

            switch (result.Result)
            {
                case ReviewCommentResult.NotFound:
                    return NotFound();
                case ReviewCommentResult.Forbidden:
                    return Forbid();
                case ReviewCommentResult.Invalid:
                    TempData[TempDataKeys.ErrorMessage] = LengthError();
                    return RedirectToAction(nameof(Edit), new { id });
            }

            await activityNotifier.CommentsChangedAsync(result.DestinationId, result.ReviewId);
            TempData[TempDataKeys.SuccessMessage] = SuccessMessages.CommentUpdated;

            return RedirectToComments(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            bool canModerate = User.IsInRole(RoleConstants.Moderator)
                || User.IsInRole(RoleConstants.Administrator);

            var result = await commentService.DeleteAsync(id, GetUserId(), canModerate);

            switch (result.Result)
            {
                case ReviewCommentResult.NotFound:
                    return NotFound();
                case ReviewCommentResult.Forbidden:
                    return Forbid();
            }

            await activityNotifier.CommentsChangedAsync(result.DestinationId, result.ReviewId);
            TempData[TempDataKeys.SuccessMessage] = SuccessMessages.CommentDeleted;

            return RedirectToComments(result);
        }

        private IActionResult RedirectToComments(ReviewCommentActionResult result)
        {
            return RedirectToAction(
                "Details",
                "Destinations",
                new { id = result.DestinationId },
                $"comments-{result.ReviewId}");
        }

        private static string LengthError()
        {
            return string.Format(
                ErrorMessages.StringLengthRange,
                "Comment",
                ReviewCommentValidationConstants.ContentMaxLength,
                ReviewCommentValidationConstants.ContentMinLength);
        }
    }
}
