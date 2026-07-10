using System.Text.Json;
using ColonyOS.Crew.Domain;
using ColonyOS.Shared.Enums.Crew;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ColonyOS.Crew.Data
{
    public class CrewDbContext : DbContext
    {
        public CrewDbContext(DbContextOptions<CrewDbContext> options) : base(options) { }

        public DbSet<ColonyCrewMember> CrewMembers => Set<ColonyCrewMember>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var skillsConverter = new ValueConverter<List<CrewSkillEnum>, string>(
                skills => JsonSerializer.Serialize(skills, JsonSerializerOptions.Default),
                value => JsonSerializer.Deserialize<List<CrewSkillEnum>>(value, JsonSerializerOptions.Default) ?? new List<CrewSkillEnum>());

            var skillsComparer = new ValueComparer<List<CrewSkillEnum>>(
                (left, right) => left != null && right != null && left.SequenceEqual(right),
                skills => skills.Aggregate(0, (hash, skill) => HashCode.Combine(hash, skill.GetHashCode())),
                skills => skills.ToList());

            modelBuilder.Entity<ColonyCrewMember>(entity =>
            {
                entity.ToTable("CrewMembers");

                entity.HasKey(c => c.Id);

                entity.Property(c => c.Name)
                    .IsRequired();

                entity.Property(c => c.Role)
                    .HasConversion<string>()
                    .IsRequired();

                entity.Property(c => c.RecoveryState)
                    .HasConversion<string>()
                    .IsRequired();

                entity.Property(c => c.Skills)
                    .HasConversion(skillsConverter)
                    .Metadata.SetValueComparer(skillsComparer);

                entity.Property(c => c.Skills)
                    .IsRequired();

                entity.OwnsOne(c => c.RecoveryDynamics, dynamics =>
                {
                    dynamics.Property(d => d.RecoveryRatePerTick)
                        .IsRequired();

                    dynamics.Property(d => d.TickInterval)
                        .HasConversion(
                            interval => interval.Ticks,
                            ticks => TimeSpan.FromTicks(ticks))
                        .IsRequired();

                    dynamics.Property(d => d.LastTickUtc)
                        .IsRequired();
                });

                entity.Navigation(c => c.RecoveryDynamics)
                    .IsRequired(false);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
