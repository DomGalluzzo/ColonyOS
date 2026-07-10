using ColonyOS.EventBus;
using ColonyOS.Shared.Enums.ColonyResources;
using ColonyOS.Shared.Enums.Task;
using ColonyOS.Shared.Enums.Tasks;
using ColonyOS.Shared.Models.Events;
using ColonyOS.Shared.Models.Requests;
using ColonyOS.Tasks.Services;
using Microsoft.Extensions.Logging;

namespace ColonyOS.Tasks.Events
{
    internal class ResourceThresholdBreachedTaskSubscriber : IEventSubscriber<ResourceThresholdBreachedEvent>
    {
        private readonly ILogger<ResourceThresholdBreachedTaskSubscriber> _logger;
        private readonly ITasksService _tasksService;

        public ResourceThresholdBreachedTaskSubscriber(
            ILogger<ResourceThresholdBreachedTaskSubscriber> logger,
            ITasksService tasksService)
        {
            _logger = logger;
            _tasksService = tasksService;
        }

        public async Task HandleAsync(ResourceThresholdBreachedEvent domainEvent, CancellationToken cancellationToken = default)
        {
            var systemReturningToNormal = domainEvent.BreachDirection == ColonyResourceBreachDirectionEnum.Normal;
            if (systemReturningToNormal)
                return;

            var existingTask = await _tasksService.TaskExistsForSystemAsync(domainEvent.TargetSystem, cancellationToken);
            if (existingTask)
                return;

            var task = await _tasksService.CreateTaskAsync(new CreateTaskRequest
            {
                Title = $"Repair {domainEvent.TargetSystem}",
                Description = $"{domainEvent.ColonyResourceType} at {domainEvent.CurrentPercentage}%",
                TaskPriority = TaskPriorityEnum.Critical,
                TaskType = TaskTypeEnum.Maintenance,
                TargetSubsystem = domainEvent.TargetSystem
            }, cancellationToken);

            _logger.LogInformation(
                "Created task {TaskId} from resource threshold event {EventId}.",
                task.Id,
                domainEvent.EventId);
        }
    }
}
