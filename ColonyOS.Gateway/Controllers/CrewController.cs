using Microsoft.AspNetCore.Mvc;
using ColonyOS.Server.Services.Interfaces;

namespace ColonyOS.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CrewController : ControllerBase
    {
        private readonly IColonyStateService _colonyStateService;

        public CrewController(IColonyStateService colonyStateService)
        {
            _colonyStateService = colonyStateService;
        }

        [HttpPost("{crewId:guid}/begin-recovery")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> BeginRecovery(Guid crewId, CancellationToken cancellationToken)
        {
            var recoveryBegan = await _colonyStateService.BeginCrewRecoveryAsync(crewId, cancellationToken);

            if (!recoveryBegan)
                return NotFound();

            return NoContent();
        }
    }
}
