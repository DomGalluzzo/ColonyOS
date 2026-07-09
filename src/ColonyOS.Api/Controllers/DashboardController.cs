using ColonyOS.Server.Models.ColonyState;
using ColonyOS.Shared.Models.Alerts;
using ColonyOS.Shared.Models.Requests;
using ColonyOS.Shared.Models.Tasks;
using ColonyOS.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace ColonyOS.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(ILogger<DashboardController> logger)
        {
            _logger = logger;
        }
    }
}
