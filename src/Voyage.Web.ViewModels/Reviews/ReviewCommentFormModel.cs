using System.ComponentModel.DataAnnotations;
using Voyage.Common.Constants.Validation;
using Voyage.Common.Messages;

namespace Voyage.Web.ViewModels.Reviews
{
    public class ReviewCommentFormModel
    {
        [Required(ErrorMessage = ErrorMessages.RequiredField)]
        [StringLength(
            ReviewCommentValidationConstants.ContentMaxLength,
            MinimumLength = ReviewCommentValidationConstants.ContentMinLength,
            ErrorMessage = ErrorMessages.StringLengthRange)]
        [Display(Name = "Comment")]
        public string Content { get; set; } = null!;
    }
}
