using DemoCompanion.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace DemoCompanion.Api.Data
{
    public class DemoCompanionDbContext(DbContextOptions<DemoCompanionDbContext> options) : DbContext(options)
    {
        public DbSet<User> User { get; set; }
        public DbSet<Vehicle> Vehicle { get; set; }
        public DbSet<Trip> Trip { get; set; }
        public DbSet<Organisation> Organisation { get; set; }
        public DbSet<IntergrationToken> IntergrationToken { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>()
                .HasOne<Organisation>()
                .WithMany()
                .HasForeignKey(p => p.OrganisationId);

            modelBuilder.Entity<Vehicle>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(p => p.UserId);

            modelBuilder.Entity<Trip>()
                .HasOne(p => p.Vehicle)
                .WithMany()
                .HasForeignKey(p => p.VehicleId);

            modelBuilder.Entity<Trip>()
               .HasOne<User>()
               .WithMany()
               .HasForeignKey(p => p.UserId);

            modelBuilder.Entity<Trip>()
              .Property(t => t.TripStatus)
              .HasConversion<string>();

            modelBuilder.Entity<Trip>()
                .Property(t => t.PaymentType)
                .HasConversion<string>();

            modelBuilder.Entity<User>()
              .Property(t => t.UserRole)
              .HasConversion<string>();

            modelBuilder.Entity<IntergrationToken>()
             .HasOne<Organisation>()
             .WithMany()
             .HasForeignKey(p => p.OrganisationId);

        }
    }
}        