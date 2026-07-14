using System.Linq.Expressions;
using Microsoft.Extensions.Logging;
using ColonyOS.Shared.Models.Events;
using ColonyOS.Shared.Repositories;
using ColonyOS.Shared.Enums.Target;
using ColonyOS.Shared.Enums.ColonyResources;
using ColonyOS.Alerts.Domain;
using Moq;

namespace ColonyOS.UnitTests.Modules.AlertsModuleTests
{
    [TestFixture]
    public class CreateAlertIfNeededAsync : BaseAlertsServiceTests
    {
        private ResourceThresholdBreachedEvent breachEvent;

        [SetUp]
        protected override void Setup()
        {
            breachEvent = new ResourceThresholdBreachedEvent();

            base.Setup();
        }

        [Test]
        public async Task ItShouldReturnColonyAlert()
        {
            var result = await alertsService.CreateAlertIfNeededAsync(colonyId, breachEvent);

            Assert.That(result, Is.TypeOf<ResourceThresholdBreachedEvent>());
        }

        [Test]
        public async Task ItShouldReturnNullIfBreachDirectionIsNormal()
        {
            breachEvent.BreachDirection = ColonyResourceBreachDirectionEnum.Normal;

            var result = await alertsService.CreateAlertIfNeededAsync(colonyId, breachEvent);

            Assert.IsNull(result);
        }

        [Test]
        public async Task ItShouldCallColonyAlertsRepositoryFindFirstOrDefaultAsync()
        {
            await alertsService.CreateAlertIfNeededAsync(colonyId, breachEvent);

            mockColonyAlertsRepository.Verify(r => r.FindFirstOrDefaultAsync(It.IsAny<Expression<Func<ColonyAlert, bool>>>(), It.IsAny<CancellationToken>()),
                Times.Once());
        }

        [Test]
        public async Task ItShouldReturnNullIfExistnigActiveAlertIsNull()
        {
            mockColonyAlertsRepository = new Mock<IRepository<ColonyAlert>>();
            alertsService = GetAlertsService();

            var result = await alertsService.CreateAlertIfNeededAsync(It.IsAny<int>(), It.IsAny<ResourceThresholdBreachedEvent>(), It.IsAny<CancellationToken>());

            Assert.IsNull(result);
        }

        [Test]
        public async Task ItShouldCallColonyAlertsRepositoryAddAsync()
        {
            await alertsService.CreateAlertIfNeededAsync(colonyId, breachEvent);

            mockColonyAlertsRepository.Verify(r => r.AddAsync(It.IsAny<ColonyAlert>(), It.IsAny<CancellationToken>()),
                Times.Once());
        }

        [Test]
        public async Task ItShouldCallAlertsUnitOfWorkSaveChangesAsync()
        {
            await alertsService.CreateAlertIfNeededAsync(colonyId, breachEvent);

            mockAlertsUnitOfWork.Verify(w => w.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once());
        }

        [Test]
        public async Task ItShouldLogWhenAlertIsCreated()
        {
            await alertsService.CreateAlertIfNeededAsync(colonyId, breachEvent);

            mockLogger.Verify(l => l.LogInformation(It.IsAny<string>(), It.IsAny<object?[]>()), Times.Once());
        }

        [Test]
        public async Task ItShouldReturnNewAlert()
        {
            breachEvent.TargetSystem = TargetSystemEnum.OxygenGenerator;
            var result = await alertsService.CreateAlertIfNeededAsync(colonyId, breachEvent);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result!.Id, Is.TypeOf<Guid>());
                Assert.That(result!.ColonyId, Is.EqualTo(colonyId));
                Assert.That(result!.Title, Is.Not.Null);
                Assert.That(result!.TargetSystem, Is.EqualTo(breachEvent.TargetSystem));
                Assert.That(result!.Message, Is.Not.Null);
                Assert.That(result!.CreatedUtc, Is.GreaterThanOrEqualTo(DateTime.UtcNow));
                Assert.That(result!.Acknowledged, Is.False);
            });
        }
    }
}
