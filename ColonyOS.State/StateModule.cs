using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using ColonyOS.State.Data;
using ColonyOS.State.Services;

namespace ColonyOS.State
{
    public static class StateModule
    {
        public static IServiceCollection AddStateModule(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<StateDbContext>(options =>
                options.UseSqlite(sqlLite =>
                {
                    sqlLite.CommandTimeout(30);
                    configuration.GetConnectionString("StateDb");
                }
            ));

            services.AddScoped<IStateService, StateService>();

            return services;
        }
    }
}
