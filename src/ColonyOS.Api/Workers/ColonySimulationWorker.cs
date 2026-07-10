using ColonyOS.Server.Services.Interfaces;

namespace ColonyOS.Server.Workers
{
    public class ColonySimulationWorker : BackgroundService
    {
        private readonly ILogger<ColonySimulationWorker> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public ColonySimulationWorker(
            ILogger<ColonySimulationWorker> logger,
            IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            using var simulationTimer = new PeriodicTimer(TimeSpan.FromSeconds(5));

            while (await simulationTimer.WaitForNextTickAsync(cancellationToken))
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var colonyStateService = scope.ServiceProvider.GetRequiredService<IColonyStateService>();

                    await colonyStateService.ProcessSimulationTick();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing colony simulation tick.");
                }
            }
        }
    }
}
