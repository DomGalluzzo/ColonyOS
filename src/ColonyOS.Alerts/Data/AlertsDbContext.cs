using ColonyOS.Alerts.Domain;
using Microsoft.EntityFrameworkCore;

namespace ColonyOS.Alerts.Data
{
    public class AlertsDbContext : DbContext
    {
        public AlertsDbContext(DbContextOptions<AlertsDbContext> options) : base(options) { }

        public DbSet<ColonyAlert> ColonyAlerts => Set<ColonyAlert>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ColonyAlert>(entity =>
            {
                entity.ToTable("Alerts");

                entity.HasKey(a => a.Id);

                entity.Property(a => a.ColonyId)
                    .IsRequired();

                entity.Property(a => a.Title)
                    .IsRequired();

                entity.Property(a => a.Message)
                    .IsRequired();

                entity.Property(a => a.Type)
                    .HasConversion<string>()
                    .IsRequired();

                entity.Property(a => a.Severity)
                    .HasConversion<string>()
                    .IsRequired();

                entity.Property(a => a.TargetSystem)
                    .HasConversion<string>()
                    .IsRequired();

                entity.Property(a => a.CreatedUtc)
                    .IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
