using FitnessProfileService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Persistence
{
    public class FitnessProfileDbContext : DbContext
    {
        public FitnessProfileDbContext(DbContextOptions<FitnessProfileDbContext> options)
              : base(options)
        {
        }

        public DbSet<FitnessProfile> FitnessProfiles { get; set; }

        public DbSet<BodyMeasurement> BodyMeasurements { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(FitnessProfileDbContext).Assembly);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return SaveChangesAsync(acceptAllChangesOnSuccess: true, cancellationToken);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            ApplyAuditTimestamps();

            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void ApplyAuditTimestamps()
        {

            var now = DateTimeOffset.UtcNow;

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                {

                    entry.Entity.CreatedAt = now;

                    entry.Entity.UpdatedAt = null;
                }
                else if (entry.State == EntityState.Modified)
                {

                    entry.Entity.UpdatedAt = now;

                    entry.Property(be => be.CreatedAt).IsModified = false;
                }

            }
        }
    }
}
