using ColonyOS.Server.Hubs;
using ColonyOS.Server.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace ColonyOS.Server.Workers
{
    public class ColonyDashboardBroadcastWorker : BackgroundService
    {
        private readonly IHubContext<ColonyDashboardHub> _hubContext;
        private readonly ILogger<ColonyDashboardBroadcastWorker> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public ColonyDashboardBroadcastWorker(
            IHubContext<ColonyDashboardHub> hubContext,
            ILogger<ColonyDashboardBroadcastWorker> logger,
            IServiceScopeFactory scopeFactory)
        {
            _hubContext = hubContext;
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            using var broadcastTimer = new PeriodicTimer(TimeSpan.FromSeconds(5));

            while (await broadcastTimer.WaitForNextTickAsync(cancellationToken))
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var colonyStateService = scope.ServiceProvider.GetRequiredService<IColonyStateService>();
                    var state = await colonyStateService.GetCurrentStateAsync(cancellationToken);

                    await _hubContext.Clients.All.SendAsync(
                        "ColonyStateUpdated",
                        state,
                        cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error broadcasting colony state.");
                }
            }
        }
    }
}
