using ColonyOS.Shared.Models.Requests;
using ColonyOS.ColonyStateService.Services.Interfaces;
using ColonyOS.Shared.Enums.Task;
using ColonyOS.Shared.Enums.Tasks;
using ColonyOS.Shared.Models.Events;
using ColonyOS.Shared.Enums.ColonyResources;

namespace ColonyOS.ColonyStateService.Services
{
    public class ResourceThresholdBreachTaskHandler : IResourceThresholdBreachTaskHandler
    {
        private readonly ITaskService _taskService;

        public ResourceThresholdBreachTaskHandler(ITaskService taskService)
        {
            _taskService = taskService;
        }

        public async Task HandleAsync(ResourceThresholdBreachedEvent breachEvent)
        {
            var existing = _taskService.TaskExistsForSystem(breachEvent.TargetSystem);
            var systemsReturningToNormal = breachEvent.BreachDirection == ColonyResourceBreachDirectionEnum.Normal;

            if (existing || systemsReturningToNormal)
                return;

            _taskService.CreateTask(new CreateTaskRequest
            {
                Title = $"Repair {breachEvent.TargetSystem}",
                Description = $"{breachEvent.ColonyResourceType} at {breachEvent.CurrentPercentage}%",
                TaskPriority = TaskPriorityEnum.Critical,
                TaskType = TaskTypeEnum.Maintenance,
                TargetSubsystem = breachEvent.TargetSystem
            });
        }
    }
}
