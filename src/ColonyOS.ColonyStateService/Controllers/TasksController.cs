using ColonyOS.Contracts.Models.Requests;
using ColonyOS.ColonyStateService.Services.Interfaces;
using ColonyOS.Contracts.Models.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace ColonyOS.ColonyStateService.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    public class TasksController : ControllerBase
    {
        private readonly IColonyStateService _colonyStateService;

        public TasksController(IColonyStateService colonyStateService)
        {
            _colonyStateService = colonyStateService;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<TaskItem>>> GetActiveTasks(CancellationToken cancellationToken)
        {
            var tasks = await _colonyStateService.GetActiveTasksAsync(cancellationToken);
            return Ok(tasks);
        }

        [HttpPost]
        public async Task<ActionResult<TaskItem>> CreateTask([FromBody] CreateTaskRequest createTaskRequest, CancellationToken cancellationToken)
        {
            var createdTask = await _colonyStateService.CreateTaskAsync(createTaskRequest, cancellationToken);
            return CreatedAtAction(nameof(GetActiveTasks), new { id = createdTask.Id }, createdTask);
        }

        [HttpPost("{taskId:guid}/assign-crew")]
        public async Task<ActionResult<TaskItem>> AssignCrewToTask(Guid taskId, [FromBody] AssignCrewToTaskRequest request, CancellationToken cancellationToken)
        {
            request.TaskId = taskId;

            var task = await _colonyStateService.AssignCrewToTaskAsync(request, cancellationToken);

            if (task == null)
                return BadRequest("Unable to assign crew member to task.");

            return Ok(task);
        }

        [HttpPost("{taskId:guid}/release-crew")]
        public async Task<IActionResult> ReleaseCrewFromTask(Guid taskId, CancellationToken cancellationToken)
        {
            var released = await _colonyStateService.ReleaseCrewFromTaskAsync(taskId, cancellationToken);

            if (!released)
                return NotFound();

            return NoContent();
        }

        [HttpPatch("status")]
        public async Task<ActionResult<TaskItem>> UpdateTaskStatus([FromBody] UpdateTaskStatusRequest updateTaskStatusRequest, CancellationToken cancellationToken)
        {
            var updatedTask = await _colonyStateService.UpdateTaskStatusAsync(updateTaskStatusRequest, cancellationToken);

            if (updatedTask is null)
                return NotFound();

            return Ok(updatedTask);
        }
    }
}
