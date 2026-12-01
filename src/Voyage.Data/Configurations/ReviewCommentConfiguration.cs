using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Voyage.Data.Models;

namespace Voyage.Data.Configurations
{
    public class ReviewCommentConfiguration : IEntityTypeConfiguration<ReviewComment>
    {
        public void Configure(EntityTypeBuilder<ReviewComment> builder)
        {
            builder.HasQueryFilter(c => !c.IsDeleted && !c.Review.IsDeleted);

            builder.Property(c => c.CreatedOn)
                .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(c => c.Review)
                .WithMany(r => r.Comments)
                .HasForeignKey(c => c.ReviewId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.Author)
                .WithMany()
                .HasForeignKey(c => c.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(c => new { c.ReviewId, c.CreatedOn });
        }
    }
}
