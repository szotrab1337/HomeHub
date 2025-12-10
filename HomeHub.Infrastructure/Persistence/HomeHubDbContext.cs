using HomeHub.Infrastructure.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HomeHub.Infrastructure.Persistence
{
    public class HomeHubDbContext(DbContextOptions<HomeHubDbContext> options)
        : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>(options)
    {
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>(entity =>
            {
                entity.Property(x => x.Name)
                    .HasMaxLength(50);

                entity.Property(x => x.Surname)
                    .HasMaxLength(50);
            });
        }
    }
}