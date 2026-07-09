using Microsoft.EntityFrameworkCore;
using ColonyOS.State.Domain;

namespace ColonyOS.State.Data
{
    public class StateDbContext : DbContext
    {
        public StateDbContext(DbContextOptions<StateDbContext> options)
            : base(options)
        {
        }

        public DbSet<ColonyResource> Resources => Set<ColonyResource>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ColonyResource>(entity =>
            {
                entity.ToTable("resources", "state");

                entity.HasKey(r => r.Id);
                entity.Property(r => r.ResourceType)
                    .HasConversion<string>()
                    .IsRequired();
                entity.Property(r => r.Percentage)
                    .IsRequired();
                entity.Property(r => r.ResourceDynamics.LastTickUtc)
                    .IsRequired();

            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
