using ColonyOS.Shared.Enums.Target;
using ColonyOS.Shared.Enums.Tasks;
using ColonyOS.Shared.Mappers;
using ColonyOS.Shared.Models.Requests;
using ColonyOS.Shared.Models.Tasks;
using ColonyOS.Tasks.Data;
using ColonyOS.Tasks.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ColonyOS.Tasks.Services
{
    internal class TasksService : ITasksService
    {
        private readonly ILogger<TasksService> _logger;
        private readonly TasksDbContext _tasksDbContext;

        private static readonly List<TaskStatusEnum> OpenStatuses =
        [
            TaskStatusEnum.InProgress,
            TaskStatusEnum.Pending,
            TaskStatusEnum.Assigned
        ];

        private static readonly List<TaskStatusEnum> TerminalStatuses =
        [
            TaskStatusEnum.Completed,
            TaskStatusEnum.Cancelled,
            TaskStatusEnum.Failed
        ];

        public TasksService(
            ILogger<TasksService> logger,
            TasksDbContext tasksDbContext)
        {
            _logger = logger;
            _tasksDbContext = tasksDbContext;
        }

        public async Task<IReadOnlyList<TaskItem>> GetActiveTasksAsync(CancellationToken cancellationToken = default)
        {
            var tasks = await _tasksDbContext.ColonyTasks
                .AsNoTracking()
                .OrderByDescending(t => t.TaskPriority)
                .ThenBy(t => t.CompletedAtUtc)
                .ToListAsync(cancellationToken);

            return tasks.Select(MapToTaskItem).ToList();
        }

        public async Task<TaskItem?> GetTaskAsync(Guid taskId, CancellationToken cancellationToken = default)
        {
            var task = await _tasksDbContext.ColonyTasks
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == taskId, cancellationToken);

            return task is null ? null : MapToTaskItem(task);
        }

        public async Task<bool> TaskExistsForSystemAsync(TargetSystemEnum targetSystem, CancellationToken cancellationToken = default)
        {
            return await _tasksDbContext.ColonyTasks
                .AsNoTracking()
                .AnyAsync(
                    task => task.TargetSystem == targetSystem && OpenStatuses.Contains(task.Status),
                    cancellationToken);
        }

        public async Task<TaskItem> CreateTaskAsync(CreateTaskRequest request, CancellationToken cancellationToken = default)
        {
            if (!request.TargetSubsystem.HasValue)
                throw new ArgumentException("Target subsystem is required.", nameof(request));

            var task = new ColonyTask
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description ?? string.Empty,
                TargetSystem = request.TargetSubsystem,
                TaskPriority = request.TaskPriority,
                TaskType = request.TaskType,
                ResourceType = SystemToResourceMapper.Map(request.TargetSubsystem.Value),
                ResourceDeltaPerTick = 2m,
                Status = TaskStatusEnum.Pending,
                ProgressPercentage = 0m,
                EstimatedTimeRemainingMinutes = request.EstimatedDurationMinutes,
                SourceAlertId = request.SourceAlertId,
                CreatedAtUtc = DateTime.UtcNow
            };

            _tasksDbContext.ColonyTasks.Add(task);
            await _tasksDbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Created colony task {TaskId} for {TargetSystem}.", task.Id, task.TargetSystem);

            return MapToTaskItem(task);
        }

        public async Task<TaskItem?> UpdateTaskStatusAsync(UpdateTaskStatusRequest request, CancellationToken cancellationToken = default)
        {
            var task = await _tasksDbContext.ColonyTasks.FindAsync([request.TaskId], cancellationToken);
            if (task is null)
                return null;

            task.Status = request.Status;

            if (request.Status == TaskStatusEnum.InProgress)
                task.StartedAtUtc ??= DateTime.UtcNow;

            if (TerminalStatuses.Contains(request.Status))
            {
                task.CompletedAtUtc ??= DateTime.UtcNow;
                task.AssignedCrewMemberId = null;
                task.AssignedAtUtc = null;
            }

            await _tasksDbContext.SaveChangesAsync(cancellationToken);

            return MapToTaskItem(task);
        }

        public async Task<TaskItem?> AssignCrewToTaskAsync(AssignCrewToTaskRequest request, CancellationToken cancellationToken = default)
        {
            var task = await _tasksDbContext.ColonyTasks.FindAsync([request.TaskId], cancellationToken);
            if (task is null || TerminalStatuses.Contains(task.Status))
                return null;

            task.AssignedCrewMemberId = request.CrewMemberId;
            task.AssignedAtUtc = DateTime.UtcNow;
            task.Status = TaskStatusEnum.Assigned;

            await _tasksDbContext.SaveChangesAsync(cancellationToken);

            return MapToTaskItem(task);
        }

        public async Task<TaskItem?> CompleteTaskAsync(Guid taskId, CancellationToken cancellationToken = default)
        {
            var task = await _tasksDbContext.ColonyTasks.FindAsync([taskId], cancellationToken);
            if (task is null)
                return null;

            task.Status = TaskStatusEnum.Completed;
            task.CompletedAtUtc = DateTime.UtcNow;
            task.AssignedCrewMemberId = null;
            task.AssignedAtUtc = null;
            task.EstimatedTimeRemainingMinutes = 0;

            await _tasksDbContext.SaveChangesAsync(cancellationToken);

            return MapToTaskItem(task);
        }

        public async Task<Guid?> ReleaseCrewFromTaskAsync(Guid taskId, CancellationToken cancellationToken = default)
        {
            var task = await _tasksDbContext.ColonyTasks.FindAsync([taskId], cancellationToken);
            if (task is null || !task.AssignedCrewMemberId.HasValue)
                return null;

            var releasedCrewMemberId = task.AssignedCrewMemberId;

            task.AssignedCrewMemberId = null;
            task.AssignedAtUtc = null;
            task.StartedAtUtc = null;

            if (!TerminalStatuses.Contains(task.Status))
                task.Status = TaskStatusEnum.Pending;

            await _tasksDbContext.SaveChangesAsync(cancellationToken);

            return releasedCrewMemberId;
        }

        public async Task SaveTaskAsync(TaskItem task, CancellationToken cancellationToken = default)
        {
            var entity = await _tasksDbContext.ColonyTasks.FindAsync([task.Id], cancellationToken);
            if (entity is null)
                return;

            ApplyTaskItem(entity, task);
            await _tasksDbContext.SaveChangesAsync(cancellationToken);
        }

        private static TaskItem MapToTaskItem(ColonyTask task)
        {
            return new TaskItem
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                TaskType = task.TaskType,
                TargetSystem = task.TargetSystem,
                ResourceType = task.ResourceType,
                ResourceDeltaPerTick = task.ResourceDeltaPerTick,
                TaskPriority = task.TaskPriority,
                Status = task.Status,
                EstimatedTimeRemainingMinutes = task.EstimatedTimeRemainingMinutes,
                CreatedAtUtc = task.CreatedAtUtc,
                StartedAtUtc = task.StartedAtUtc,
                CompletedAtUtc = task.CompletedAtUtc,
                AssignedAtUtc = task.AssignedAtUtc,
                SourceAlertId = task.SourceAlertId,
                AssignedCrewMemberId = task.AssignedCrewMemberId,
                ProgressPercentage = task.ProgressPercentage,
                StartingResourcePercentage = task.StartingResourcePercentage,
                TargetResourcePercentage = task.TargetResourcePercentage
            };
        }

        private static void ApplyTaskItem(ColonyTask entity, TaskItem task)
        {
            entity.Title = task.Title;
            entity.Description = task.Description;
            entity.TaskType = task.TaskType;
            entity.TargetSystem = task.TargetSystem;
            entity.ResourceType = task.ResourceType;
            entity.ResourceDeltaPerTick = task.ResourceDeltaPerTick;
            entity.TaskPriority = task.TaskPriority;
            entity.Status = task.Status;
            entity.EstimatedTimeRemainingMinutes = task.EstimatedTimeRemainingMinutes;
            entity.StartedAtUtc = task.StartedAtUtc;
            entity.CompletedAtUtc = task.CompletedAtUtc;
            entity.AssignedAtUtc = task.AssignedAtUtc;
            entity.SourceAlertId = task.SourceAlertId;
            entity.AssignedCrewMemberId = task.AssignedCrewMemberId;
            entity.ProgressPercentage = task.ProgressPercentage;
            entity.StartingResourcePercentage = task.StartingResourcePercentage;
            entity.TargetResourcePercentage = task.TargetResourcePercentage;
        }
    }
}
