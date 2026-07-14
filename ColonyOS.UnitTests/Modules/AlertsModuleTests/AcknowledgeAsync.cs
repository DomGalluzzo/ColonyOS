using ColonyOS.Alerts.Domain;
using ColonyOS.Shared.Repositories;
using Moq;

namespace ColonyOS.UnitTests.Modules.AlertsModuleTests
{
    [TestFixture]
    public class AcknowledgeAsync : BaseAlertsServiceTests
    {
        [Test]
        public async Task ItShouldReturnBool()
        {
            var result = await alertsService.AcknowledgeAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>());

            Assert.That(result, Is.TypeOf<bool>());
        }

        [Test]
        public async Task ItShouldCallColonyAlertsRepositoryGetByIdAsyc()
        {
            await alertsService.AcknowledgeAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>());

            mockColonyAlertsRepository.Verify(db => db.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                Times.Once());
        }

        [Test]
        public async Task ItShouldReturnFalseIfAlertIsNull()
        {
            var newAlertGuid = new Guid();
            mockColonyAlertsRepository = new Mock<IRepository<ColonyAlert>>();
            alertsService = GetAlertsService();

            var result = await alertsService.AcknowledgeAsync(newAlertGuid, It.IsAny<CancellationToken>());

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task ItShouldSetAcknowledgmentIfAlertExists()
        {
            var existingAlert = new ColonyAlert
            {
                Id = colonyAlertGuid,
                Title = "Title",
                Message = "Message"
            };

            mockColonyAlertsRepository
                .Setup(db => db.GetByIdAsync(colonyAlertGuid, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingAlert);

            alertsService = GetAlertsService();

            var result = await alertsService.AcknowledgeAsync(colonyAlertGuid, CancellationToken.None);

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.True);
                Assert.That(existingAlert.Acknowledged, Is.True);
                Assert.That(existingAlert.AcknowledgedAtUtc, Is.Not.Null);
            });

            mockAlertsUnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task ItShouldCallUnitOfWorkSaveChangesAsync()
        {
            await alertsService.AcknowledgeAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>());

            mockAlertsUnitOfWork.Verify(db => db.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once());
        }
    }
}
