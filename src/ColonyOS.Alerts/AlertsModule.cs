using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using ColonyOS.Alerts.Data;
using ColonyOS.Alerts.Events;
using ColonyOS.Alerts.Services;
using ColonyOS.EventBus;
using ColonyOS.Shared.Models.Events;

namespace ColonyOS.Alerts
{
    public static class AlertsModule
    {
        public static IServiceCollection AddAlertsModule(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<AlertsDbContext>(options =>
                options.UseSqlite(
                    configuration.GetConnectionString("AlertsDb")
                        ?? throw new InvalidOperationException("Connection string 'AlertsDb' is not configured."),
                    sqlLite => sqlLite.CommandTimeout(30)
            ));

            services.AddScoped<IAlertsService, AlertsService>();
            services.AddScoped<IEventSubscriber<ResourceThresholdBreachedEvent>, ResourceThresholdBreachedAlertSubscriber>();

            return services;
        }
    }
}
