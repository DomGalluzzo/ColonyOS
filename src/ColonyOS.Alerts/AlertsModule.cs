using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using ColonyOS.Alerts.Data;
using ColonyOS.Alerts.Services;

namespace ColonyOS.Alerts
{
    public static class AlertsModule
    {
        public static IServiceCollection AddAlertsModule(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<AlertsDbContext>(options =>
                options.UseSqlite(sqlLite =>
                {
                    sqlLite.CommandTimeout(30);
                    configuration.GetConnectionString("AlertsDb");
                }
            ));

            services.AddScoped<IAlertsService, AlertsService>();

            return services;
        }
    }
}
