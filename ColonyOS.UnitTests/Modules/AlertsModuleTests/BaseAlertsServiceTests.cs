using Microsoft.Extensions.Logging;
using ColonyOS.Alerts.Data;
using ColonyOS.Alerts.Services;
using Moq;
using ColonyOS.Shared.Repositories;
using ColonyOS.Alerts.Domain;

namespace ColonyOS.UnitTests.Modules.AlertsModuleTests
{
    public abstract class BaseAlertsServiceTests
    {
        protected int colonyId;
        protected Guid colonyAlertGuid;

        protected Mock<ILogger<AlertsService>> mockLogger;
        protected Mock<IRepository<ColonyAlert>> mockColonyAlertsRepository;
        protected Mock<IAlertsUnitOfWork> mockAlertsUnitOfWork;

        protected AlertsService alertsService;

        [SetUp]
        protected virtual void Setup()
        {
            colonyId = 1;
            colonyAlertGuid = new Guid();

            mockLogger = new Mock<ILogger<AlertsService>>();
            mockColonyAlertsRepository = GetMockColonyAlertsRepository();
            mockAlertsUnitOfWork = GetMockAlertsUnitOfWork();

            alertsService = GetAlertsService();
        }

        protected virtual Mock<IRepository<ColonyAlert>> GetMockColonyAlertsRepository()
        {
            var mockRepo = new Mock<IRepository<ColonyAlert>>();
            mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<object>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ColonyAlert()
                {
                    Id = colonyAlertGuid,
                    Title = "Title",
                    Message = "Message"
                });

            return mockRepo;
        }

        protected virtual Mock<IAlertsUnitOfWork> GetMockAlertsUnitOfWork()
        {
            var mockUnitOfWork = new Mock<IAlertsUnitOfWork>();

            return mockUnitOfWork;
        }

        protected virtual AlertsService GetAlertsService()
        {
            return new AlertsService(mockLogger.Object,
                mockColonyAlertsRepository.Object,
                mockAlertsUnitOfWork.Object);
        }
    }
}
