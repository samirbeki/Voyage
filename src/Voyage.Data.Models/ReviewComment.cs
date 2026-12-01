using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Voyage.Common.Constants.Validation;

namespace Voyage.Data.Models
{
    public class ReviewComment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(ReviewCommentValidationConstants.ContentMaxLength)]
        public string Content { get; set; } = null!;

        public DateTime CreatedOn { get; set; }

        public DateTime? ModifiedOn { get; set; }

        public bool IsDeleted { get; set; }

        public int ReviewId { get; set; }

        public Review Review { get; set; } = null!;

        [Required]
        public string AuthorId { get; set; } = null!;

        public IdentityUser Author { get; set; } = null!;
    }
}
