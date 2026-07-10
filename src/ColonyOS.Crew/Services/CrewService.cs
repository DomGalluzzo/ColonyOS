using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using ColonyOS.Crew.Data;
using ColonyOS.Crew.Domain;
using ColonyOS.Shared.Enums.Crew;
using ColonyOS.Shared.Models.Crew;

namespace ColonyOS.Crew.Services
{
    internal class CrewService : ICrewService
    {
        private readonly ILogger<CrewService> _logger;
        private readonly CrewDbContext _crewDbContext;

        public CrewService(ILogger<CrewService> logger, CrewDbContext crewDbContext)
        {
            _logger = logger;
            _crewDbContext = crewDbContext;
        }

        public async Task<IReadOnlyList<CrewMember>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var crewMembers = await _crewDbContext.CrewMembers
                .AsNoTracking()
                .OrderBy(crew => crew.Name)
                .ToListAsync(cancellationToken);

            return crewMembers.Select(MapToCrewMember).ToList();
        }

        public async Task<CrewMember?> GetByIdAsync(Guid crewId, CancellationToken cancellationToken = default)
        {
            var crewMember = await _crewDbContext.CrewMembers
                .AsNoTracking()
                .FirstOrDefaultAsync(crew => crew.Id == crewId, cancellationToken);

            return crewMember is null ? null : MapToCrewMember(crewMember);
        }

        public async Task<bool> BeginRecoveryAsync(Guid crewId, CancellationToken cancellationToken = default)
        {
            var crewMember = await _crewDbContext.CrewMembers.FindAsync([crewId], cancellationToken);
            if (crewMember is null || !CanBeginRecovery(crewMember))
                return false;

            crewMember.IsAvailable = false;
            crewMember.RecoveryState = CrewRecoveryStateEnum.Recovering;
            crewMember.RecoveryDynamics = new CrewRecoveryDynamics
            {
                RecoveryRatePerTick = 5m,
                TickInterval = TimeSpan.FromSeconds(5),
                LastTickUtc = DateTime.UtcNow
            };

            await _crewDbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Crew member {CrewMemberId} began recovery.", crewId);

            return true;
        }

        public async Task<bool> AssignToTaskAsync(Guid crewId, Guid taskId, CancellationToken cancellationToken = default)
        {
            var crewMember = await _crewDbContext.CrewMembers.FindAsync([crewId], cancellationToken);
            if (crewMember is null || !crewMember.IsAvailable || crewMember.CurrentTaskId.HasValue)
                return false;

            crewMember.IsAvailable = false;
            crewMember.CurrentTaskId = taskId;

            await _crewDbContext.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> ReleaseFromTaskAsync(Guid crewId, CancellationToken cancellationToken = default)
        {
            var crewMember = await _crewDbContext.CrewMembers.FindAsync([crewId], cancellationToken);
            if (crewMember is null)
                return false;

            crewMember.IsAvailable = true;
            crewMember.CurrentTaskId = null;

            await _crewDbContext.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task SaveCrewMemberAsync(CrewMember crewMember, CancellationToken cancellationToken = default)
        {
            var entity = await _crewDbContext.CrewMembers.FindAsync([crewMember.Id], cancellationToken);
            if (entity is null)
                return;

            ApplyCrewMember(entity, crewMember);
            await _crewDbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task SaveCrewMembersAsync(IEnumerable<CrewMember> crewMembers, CancellationToken cancellationToken = default)
        {
            foreach (var crewMember in crewMembers)
            {
                await SaveCrewMemberAsync(crewMember, cancellationToken);
            }
        }

        private static bool CanBeginRecovery(ColonyCrewMember crewMember)
        {
            if (crewMember.Fatigue <= 0) return false;
            if (crewMember.CurrentTaskId.HasValue) return false;
            if (crewMember.RecoveryState == CrewRecoveryStateEnum.Recovering) return false;

            return true;
        }

        private static CrewMember MapToCrewMember(ColonyCrewMember crewMember)
        {
            return new CrewMember
            {
                Id = crewMember.Id,
                Name = crewMember.Name,
                Role = crewMember.Role,
                Fatigue = crewMember.Fatigue,
                RecoveryState = crewMember.RecoveryState,
                RecoveryDynamics = crewMember.RecoveryDynamics,
                IsAvailable = crewMember.IsAvailable,
                CurrentTaskId = crewMember.CurrentTaskId,
                Skills = crewMember.Skills.ToList()
            };
        }

        private static void ApplyCrewMember(ColonyCrewMember entity, CrewMember crewMember)
        {
            entity.Name = crewMember.Name;
            entity.Role = crewMember.Role;
            entity.Fatigue = crewMember.Fatigue;
            entity.RecoveryState = crewMember.RecoveryState;
            entity.RecoveryDynamics = crewMember.RecoveryDynamics;
            entity.IsAvailable = crewMember.IsAvailable;
            entity.CurrentTaskId = crewMember.CurrentTaskId;
            entity.Skills = crewMember.Skills.ToList();
        }

    }
}
