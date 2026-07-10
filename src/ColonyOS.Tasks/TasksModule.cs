using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ColonyOS.Tasks.Data;
using ColonyOS.Tasks.Services;

namespace ColonyOS.Tasks
{
    public static class TasksModule
    {
        public static IServiceCollection AddTasksModule(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<TasksDbContext>(options =>
            {
                options.UseSqlite(sqlLite =>
                {
                    sqlLite.CommandTimeout(30);
                    configuration.GetConnectionString("TasksDb");
                });
            });

            services.AddScoped<ITasksService, TasksService>();

            return services;
        }
    }
}
