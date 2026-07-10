using ColonyOS.Tasks.Domain;
using Microsoft.EntityFrameworkCore;

namespace ColonyOS.Tasks.Data
{
    public class TasksDbContext : DbContext
    {
        public TasksDbContext(DbContextOptions<TasksDbContext> options) : base(options) { }

        public DbSet<ColonyTask> ColonyTasks => Set<ColonyTask>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ColonyTask>(entity =>
            {
                entity.ToTable("ColonyTasks", "tasks");

                entity.HasKey(t => t.Id);

                entity.Property(t => t.Title)
                    .IsRequired();

                entity.Property(t => t.Description)
                    .IsRequired();

                entity.Property(r => r.TaskType)
                    .HasConversion<string>()
                    .IsRequired();

                entity.Property(r => r.TargetSystem)
                    .HasConversion<string>();

                entity.Property(r => r.ResourceType)
                    .HasConversion<string>()
                    .IsRequired();

                entity.Property(r => r.TaskPriority)
                    .HasConversion<string>()
                    .IsRequired();

                entity.Property(r => r.Status)
                    .HasConversion<string>()
                    .IsRequired();

                entity.Property(r => r.EstimatedTimeRemainingMinutes)
                    .IsRequired();

                entity.Property(r => r.CreatedAtUtc)
                    .IsRequired();

                entity.Property(r => r.ProgressPercentage)
                    .IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
