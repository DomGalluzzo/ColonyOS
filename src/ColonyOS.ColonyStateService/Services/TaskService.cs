using ColonyOS.ColonyStateService.Rules.Interfaces;
using ColonyOS.ColonyStateService.Services.Interfaces;
using ColonyOS.Contracts.Enums.Target;
using ColonyOS.Contracts.Enums.Tasks;
using ColonyOS.Contracts.Mappers;
using ColonyOS.Contracts.Models.Crew;
using ColonyOS.Contracts.Models.Requests;
using ColonyOS.Contracts.Models.Tasks;

namespace ColonyOS.ColonyStateService.Services
{
    public class TaskService : ITaskService
    {
        private readonly IEnumerable<ICrewAssignmentRule> _crewAssignmentRules;
        private readonly List<TaskItem> _tasks = new();

        public TaskService(IEnumerable<ICrewAssignmentRule> crewAssignmentRules)
        {
            _crewAssignmentRules = crewAssignmentRules;
        }
        
        public IReadOnlyList<TaskItem> GetActiveTasks(CancellationToken cancellationToken = default)
        {
            return _tasks
                .OrderByDescending(t => t.TaskPriority)
                .ThenBy(t => t.CompletedAtUtc)
                .ToList();
        }

        public bool TaskExistsForSystem(TargetSystemEnum targetSystem)
        {
            return _tasks.Any(t => t.TargetSystem == targetSystem && IsOpenStatus(t.Status));
        }

        public TaskItem CreateTask(CreateTaskRequest request)
        {
            if (!request.TargetSubsystem.HasValue)
                throw new ArgumentException("Target subsystem is required.", nameof(request));

            var resourceType = SystemToResourceMapper.Map(request.TargetSubsystem.Value);
            var requiredSkills = ResourceToCrewSkillMapper.Map(resourceType).ToList();

            var newTask = new TaskItem()
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description ?? string.Empty,
                TargetSystem = request.TargetSubsystem,
                TaskPriority = request.TaskPriority,
                TaskType = request.TaskType,
                ResourceType = resourceType,
                RequiredSkills = requiredSkills,
                ResourceDeltaPerTick = 2m,
                Status = TaskStatusEnum.Pending,
                ProgressPercentage = 0m,
                CreatedAtUtc = DateTime.UtcNow
            };

            _tasks.Add(newTask);

            return newTask;
        }

        public TaskItem? UpdateTaskStatus(UpdateTaskStatusRequest taskStatusRequest, List<CrewMember> crewMembers)
        {
            var existingTask = FindTask(taskStatusRequest.TaskId);
            if (existingTask is null) return null;

            existingTask.Status = taskStatusRequest.Status;

            if (taskStatusRequest.Status == TaskStatusEnum.InProgress)
                existingTask.StartedAtUtc ??= DateTime.UtcNow;

            if (IsTerminalStatus(taskStatusRequest.Status))
                ReleaseAssignedCrew(existingTask, crewMembers);

            return existingTask;
        }

        public TaskItem? AssignCrewToTask(AssignCrewToTaskRequest request, List<CrewMember> crewMembers)
        {
            var task = FindTask(request.TaskId);

            if (task == null || IsTerminalStatus(task.Status))
                return null;

            var crewMember = crewMembers.FirstOrDefault(c => c.Id == request.CrewMemberId);

            if (crewMember == null)
                return null;

            if (_crewAssignmentRules.Any(rule => !rule.CanAssign(task, crewMember)))
                return null;

            if (task.AssignedCrewMemberId.HasValue)
                ReleaseCrewFromTask(request.TaskId, crewMembers);

            task.AssignedCrewMemberId = crewMember.Id;
            task.AssignedAtUtc = DateTime.UtcNow;
            task.Status = TaskStatusEnum.Assigned;

            crewMember.IsAvailable = false;
            crewMember.CurrentTaskId = task.Id;

            return task;
        }

        public TaskItem? CompleteTask(Guid taskId, List<CrewMember> crewMembers)
        {
            var task = FindTask(taskId);
            if (task == null) return null;

            task.Status = TaskStatusEnum.Completed;
            task.CompletedAtUtc = DateTime.UtcNow;

            ReleaseAssignedCrew(task, crewMembers);

            return task;
        }

        public bool ReleaseCrewFromTask(Guid taskId, List<CrewMember> crewMembers)
        {
            var task = FindTask(taskId);

            if (task == null) return false;
            if (!task.AssignedCrewMemberId.HasValue) return false;

            ReleaseAssignedCrew(task, crewMembers);

            if (!IsTerminalStatus(task.Status))
                task.Status = TaskStatusEnum.Pending;

            task.AssignedAtUtc = null;
            task.StartedAtUtc = null;

            return true;
        }

        private TaskItem? FindTask(Guid taskId)
        {
            return _tasks.FirstOrDefault(task => task.Id == taskId);
        }

        private static void ReleaseAssignedCrew(TaskItem task, List<CrewMember> crewMembers)
        {
            if (!task.AssignedCrewMemberId.HasValue) return;

            var crewMember = crewMembers.FirstOrDefault(crew => crew.Id == task.AssignedCrewMemberId.Value);

            if (crewMember != null)
            {
                crewMember.IsAvailable = true;
                crewMember.CurrentTaskId = null;
            }

            task.AssignedCrewMemberId = null;
        }

        private static bool IsOpenStatus(TaskStatusEnum status)
        {
            return status is TaskStatusEnum.InProgress or TaskStatusEnum.Pending or TaskStatusEnum.Assigned;
        }

        private static bool IsTerminalStatus(TaskStatusEnum status)
        {
            return status is TaskStatusEnum.Completed or TaskStatusEnum.Cancelled or TaskStatusEnum.Failed;
        }
    }
}
