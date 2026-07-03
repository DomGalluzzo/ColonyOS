using Microsoft.AspNetCore.Mvc;
using ColonyOS.ColonyStateService.Services.Interfaces;

namespace ColonyOS.ColonyStateService.Controllers
{
    [ApiController]
    [Route("api/crew-members")]
    public class CrewMembersController : ControllerBase
    {
        private readonly IColonyStateService _colonyStateService;

        public CrewMembersController(IColonyStateService colonyStateService)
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
