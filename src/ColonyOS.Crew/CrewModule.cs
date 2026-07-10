using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ColonyOS.Crew.Data;
using ColonyOS.Crew.Services;

namespace ColonyOS.Crew
{
    public static class CrewModule
    {
        public static IServiceCollection AddCrewModule(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<CrewDbContext>(options =>
                options.UseSqlite(
                    configuration.GetConnectionString("CrewDb")
                        ?? throw new InvalidOperationException("Connection string 'CrewDb' is not configured."),
                    sqlLite => sqlLite.CommandTimeout(30)
            ));

            services.AddScoped<ICrewService, CrewService>();

            return services;
        }
    }
}
