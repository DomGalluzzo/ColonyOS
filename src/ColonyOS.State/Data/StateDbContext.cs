using Microsoft.EntityFrameworkCore;
using ColonyOS.State.Domain;

namespace ColonyOS.State.Data
{
    public class StateDbContext : DbContext
    {
        public StateDbContext(DbContextOptions<StateDbContext> options) : base(options) {}

        public DbSet<ColonyResource> Resources => Set<ColonyResource>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ColonyResource>(entity =>
            {
                entity.ToTable("Resources");

                entity.HasKey(r => r.Id);
                entity.Property(r => r.ResourceType)
                    .HasConversion<string>()
                    .IsRequired();
                entity.Property(r => r.Percentage)
                    .IsRequired();
                entity.OwnsOne(r => r.ResourceDynamics, dynamics =>
                {
                    dynamics.Property(d => d.BaseRatePerTick)
                        .IsRequired();

                    dynamics.Property(d => d.Trend)
                        .HasConversion<string>()
                        .IsRequired();

                    dynamics.Property(d => d.Modifier)
                        .IsRequired();

                    dynamics.Property(d => d.IsPaused)
                        .IsRequired();

                    dynamics.Property(d => d.TickInterval)
                        .HasConversion(
                            interval => interval.Ticks,
                            ticks => TimeSpan.FromTicks(ticks))
                        .IsRequired();

                    dynamics.Property(d => d.LastTickUtc)
                        .IsRequired();
                });

            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
