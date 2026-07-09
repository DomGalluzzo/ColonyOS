using ColonyOS.Server.Hubs;
using ColonyOS.Server.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace ColonyOS.Server.Workers
{
    public class ColonyDashboardBroadcastWorker : BackgroundService
    {
        private readonly IColonyStateService _colonyStateService;
        private readonly IHubContext<ColonyDashboardHub> _hubContext;
        private readonly ILogger<ColonyDashboardBroadcastWorker> _logger;

        public ColonyDashboardBroadcastWorker(IColonyStateService colonyStateService,
            IHubContext<ColonyDashboardHub> hubContext,
            ILogger<ColonyDashboardBroadcastWorker> logger)
        {
            _colonyStateService = colonyStateService;
            _hubContext = hubContext;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            using var broadcastTimer = new PeriodicTimer(TimeSpan.FromSeconds(5));

            while (await broadcastTimer.WaitForNextTickAsync(cancellationToken))
            {
                try
                {
                    var state = await _colonyStateService.GetCurrentStateAsync(cancellationToken);

                    await _hubContext.Clients.All.SendAsync(
                        "ColonyStateUpdated",
                        state,
                        cancellationToken
                    );
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing colony simulation tick");
                }
            }
        }
    }
}
