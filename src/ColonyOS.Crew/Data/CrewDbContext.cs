using Microsoft.EntityFrameworkCore;
using ColonyOS.Crew.Domain;

namespace ColonyOS.Crew.Data
{
    public class CrewDbContext : DbContext
    {
        public CrewDbContext(DbContextOptions<CrewDbContext> options) : base(options) { }

        public DbSet<ColonyCrewMember> CrewMembers => Set<ColonyCrewMember>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ColonyCrewMember>(entity =>
            {
                entity.ToTable("CrewMember", "dbo");

                entity.HasKey(c => c.Id);

                entity.Property(c => c.Name)
                    .IsRequired();

                entity.Property(c => c.Role)
                    .HasConversion<string>()
                    .IsRequired();

                entity.Property(c => c.RecoveryState)
                    .HasConversion<string>()
                    .IsRequired();

                entity.Property(c => c.RecoveryDynamics)
                    .HasConversion<string>();

                entity.Property(c => c.Skills)
                    .HasConversion<List<string>>()
                    .IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
