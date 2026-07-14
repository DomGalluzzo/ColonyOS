using Microsoft.Extensions.Logging;
using ColonyOS.Alerts.Data;
using ColonyOS.Alerts.Services;
using Moq;

namespace ColonyOS.UnitTests.Modules.AlertsModuleTests
{
    public abstract class BaseAlertsServiceTests
    {
        protected int colonyId;

        protected Mock<ILogger<AlertsService>> mockLogger;
        protected Mock<AlertsDbContext> mockAlertsDbContext;

        protected AlertsService alertsService;

        [SetUp]
        protected virtual void Setup()
        {
            colonyId = 1;

            mockLogger = new Mock<ILogger<AlertsService>>();
            mockAlertsDbContext = GetMockAlertsDbContext();

            alertsService = GetAlertsService();
        }

        protected virtual Mock<AlertsDbContext> GetMockAlertsDbContext()
        {
            var mockDbContext = new Mock<AlertsDbContext>();

            return mockDbContext;
        }

        protected virtual AlertsService GetAlertsService()
        {
            return new AlertsService(mockLogger.Object,
                mockAlertsDbContext.Object);
        }
    }
}
