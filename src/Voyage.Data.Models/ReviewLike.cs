using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Voyage.Data.Models
{
    public class ReviewLike
    {
        public int ReviewId { get; set; }

        public Review Review { get; set; } = null!;

        [Required]
        public string UserId { get; set; } = null!;

        public IdentityUser User { get; set; } = null!;

        public DateTime LikedOn { get; set; }
    }
}
