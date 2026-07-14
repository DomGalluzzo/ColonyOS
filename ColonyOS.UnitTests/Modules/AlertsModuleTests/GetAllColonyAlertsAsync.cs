using Moq;
using ColonyOS.Alerts.Domain;
using System.Linq.Expressions;

namespace ColonyOS.UnitTests.Modules.AlertsModuleTests
{
    [TestFixture]
    public class GetAllColonyAlertsAsync : BaseAlertsServiceTests
    {
        [Test]
        public async Task ItShouldReturnReadOnlyCollectionOfColonyAlert()
        {
            var alerts = await alertsService.GetAllColonyAlertsAsync(colonyId);

            Assert.That(alerts, Is.TypeOf<IReadOnlyCollection<ColonyAlert>>());
        }

        [Test]
        public async Task ItShouldCallAlertsDbContextOnce()
        {
            await alertsService.GetAllColonyAlertsAsync(colonyId);

            mockColonyAlertsRepository.Verify(repo => repo.FindAsync(It.IsAny<Expression<Func<ColonyAlert, bool>>>(), It.IsAny<CancellationToken>()),
                Times.Once());
        }

        [Test]
        public async Task ItShouldOnlyReturnAlertsForColonyId()
        {
            var alerts = await alertsService.GetAllColonyAlertsAsync(colonyId);

            Assert.That(alerts.All(alert => alert.ColonyId == colonyId), Is.True);
        }
    }
}
