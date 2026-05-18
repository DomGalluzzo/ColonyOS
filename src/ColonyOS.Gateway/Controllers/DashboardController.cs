using ColonyOS.ColonyStateService.Models.ColonyState;
using ColonyOS.Contracts.Models.Alerts;
using ColonyOS.Contracts.Models.Requests;
using ColonyOS.Contracts.Models.Tasks;
using ColonyOS.Gateway.Services;
using Microsoft.AspNetCore.Mvc;

namespace ColonyOS.Gateway.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly IColonyStateGatewayClient _colonyStateGatewayClient;

        public DashboardController(IColonyStateGatewayClient colonyStateGatewayClient)
        {
            _colonyStateGatewayClient = colonyStateGatewayClient;
        }

        [HttpGet("state")]
        [ProducesResponseType(typeof(ColonyState), StatusCodes.Status200OK)]
        public async Task<ActionResult<ColonyState>> GetStateAsync(CancellationToken cancellationToken)
        {
            var state = await _colonyStateGatewayClient.GetCurrentStateAsync(cancellationToken);
            return Ok(state);
        }

        [HttpGet("alerts")]
        [ProducesResponseType(typeof(List<Alert>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<Alert>>> GetAlertsAsync(CancellationToken cancellationToken)
        {
            var alerts = await _colonyStateGatewayClient.GetAlertsAsync(cancellationToken);
            return Ok(alerts.ToList());
        }

        [HttpPost("alerts/{alertId:guid}/acknowledge")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AcknowledgeAlertAsync(Guid alertId, CancellationToken cancellationToken)
        {
            var acknowledged = await _colonyStateGatewayClient.AcknowledgeAlertAsync(alertId, cancellationToken);

            if (!acknowledged)
                return NotFound();

            return NoContent();
        }

        [HttpGet("tasks")]
        public async Task<ActionResult<IReadOnlyList<TaskItem>>> GetActiveTasksAsync(CancellationToken cancellationToken)
        {
            var tasks = await _colonyStateGatewayClient.GetActiveTasksAsync(cancellationToken);
            return Ok(tasks);
        }

        [HttpPost("tasks")]
        public async Task<ActionResult<TaskItem>> CreateTaskAsync([FromBody] CreateTaskRequest request, CancellationToken cancellationToken)
        {
            var createdTask = await _colonyStateGatewayClient.CreateTaskAsync(request, cancellationToken);

            return CreatedAtAction(nameof(GetActiveTasksAsync), new { id = createdTask.Id }, createdTask);
        }

        [HttpPatch("tasks/status")]
        public async Task<ActionResult<TaskItem>> UpdateTaskStatusAsync(UpdateTaskStatusRequest taskStatusRequest, CancellationToken cancellationToken)
        {
            var updatedTask = await _colonyStateGatewayClient.UpdateTaskStatusAsync(taskStatusRequest, cancellationToken);

            if (updatedTask is null)
                return NotFound();

            return Ok(updatedTask);
        }

        [HttpPost("tasks/{taskId:guid}/assign-crew")]
        public async Task<ActionResult<TaskItem>> AssignCrewToTaskAsync(Guid taskId, [FromBody] AssignCrewToTaskRequest request, CancellationToken cancellationToken)
        {
            request.TaskId = taskId;
            var assignedTask = await _colonyStateGatewayClient.AssignCrewToTaskAsync(request, cancellationToken);

            if (assignedTask is null)
                return BadRequest("Unable to assign crew member to task.");

            return Ok(assignedTask);
        }

        [HttpPost("tasks/{taskId:guid}/release-crew")]
        public async Task<IActionResult> ReleaseCrewFromTaskAsync(Guid taskId, CancellationToken cancellationToken)
        {
            var released = await _colonyStateGatewayClient.ReleaseCrewFromTaskAsync(taskId, cancellationToken);

            if (!released)
                return NotFound();

            return NoContent();
        }

        [HttpPost("crew/{crewId:guid}/begin-recovery")]
        public async Task<ActionResult<bool>> BeginCrewRecoveryAsync(Guid crewId, CancellationToken cancellationToken)
        {
            var recoveryBegan = await _colonyStateGatewayClient.BeginCrewRecoveryAsync(crewId, cancellationToken);

            if (!recoveryBegan)
                return NotFound();

            return NoContent();
        }
    }
}
