using Microsoft.EntityFrameworkCore;
using Time2Go.Models;

namespace Time2Go.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<EmployeeProfile> EmployeeProfiles { get; set; }
        public DbSet<BusinessProfile> BusinessProfiles { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<Branch> Branches { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // One-to-one User <-> EmployeeProfile
            modelBuilder.Entity<EmployeeProfile>()
                .HasOne(e => e.User)
                .WithOne(u => u.EmployeeProfile)
                .HasForeignKey<EmployeeProfile>(e => e.UserId);

            // One-to-one User <-> BusinessProfile
            modelBuilder.Entity<BusinessProfile>()
                .HasOne(b => b.User)
                .WithOne(u => u.BusinessProfile)
                .HasForeignKey<BusinessProfile>(b => b.UserId);
        }
    }
}
