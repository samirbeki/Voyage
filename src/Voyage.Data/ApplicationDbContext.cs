using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Voyage.Data.Models;

namespace Voyage.Data
{
    public class ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Category> Categories { get; set; } = null!;

        public DbSet<Destination> Destinations { get; set; } = null!;

        public DbSet<Trip> Trips { get; set; } = null!;

        public DbSet<TripDestination> TripDestinations { get; set; } = null!;

        public DbSet<Expense> Expenses { get; set; } = null!;

        public DbSet<Review> Reviews { get; set; } = null!;

        public DbSet<ReviewLike> ReviewLikes { get; set; } = null!;

        public DbSet<ReviewComment> ReviewComments { get; set; } = null!;

        public DbSet<Favorite> Favorites { get; set; } = null!;

        public DbSet<PackingItem> PackingItems { get; set; } = null!;

        public DbSet<ExpertTip> ExpertTips { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
