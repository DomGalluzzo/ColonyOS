using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ColonyOS.Tasks.Data;
using ColonyOS.EventBus;
using ColonyOS.Shared.Models.Events;
using ColonyOS.Tasks.Events;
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
                options.UseSqlite(
                    configuration.GetConnectionString("TasksDb")
                        ?? throw new InvalidOperationException("Connection string 'TasksDb' is not configured."),
                    sqlLite => sqlLite.CommandTimeout(30));
            });

            services.AddScoped<ITasksService, TasksService>();
            services.AddScoped<IEventSubscriber<ResourceThresholdBreachedEvent>, ResourceThresholdBreachedTaskSubscriber>();

            return services;
        }
    }
}
