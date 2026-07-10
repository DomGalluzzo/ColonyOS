using ColonyOS.Alerts.Domain;
using ColonyOS.Alerts.Services;
using Microsoft.AspNetCore.Mvc;

namespace ColonyOS.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlertsController : ControllerBase
    {
        private const int DefaultColonyId = 1;

        private readonly IAlertsService _alertService;

        public AlertsController(IAlertsService alertService)
        {
            _alertService = alertService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyCollection<ColonyAlert>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyCollection<ColonyAlert>>> GetAll(CancellationToken cancellationToken)
        {
            var alerts = await _alertService.GetAllColonyAlertsAsync(DefaultColonyId, cancellationToken);

            return Ok(alerts);
        }

        [HttpPost("{alertId:guid}/acknowledge")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Acknowledge(Guid alertId, CancellationToken cancellationToken)
        {
            var acknowledged = await _alertService.AcknowledgeAsync(alertId, cancellationToken);

            if (!acknowledged)
                return NotFound();

            return NoContent();
        }
    }
}
