using Moq;
using ColonyOS.Alerts.Domain;

namespace ColonyOS.UnitTests.Modules.AlertsModuleTests
{
    [TestFixture]
    public class GetAllAlertsAsync : BaseAlertsServiceTests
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

            mockAlertsDbContext.Verify(context => context.ColonyAlerts, Times.Once());
        }

        [Test]
        public async Task ItShouldOnlyReturnAlertsForColonyId()
        {
            var alerts = await alertsService.GetAllColonyAlertsAsync(colonyId);

            Assert.That(alerts.All(alert => alert.ColonyId == colonyId), Is.True);
        }
    }
}
