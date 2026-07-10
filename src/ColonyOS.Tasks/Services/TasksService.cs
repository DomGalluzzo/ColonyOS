using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ColonyOS.EventBus;
using ColonyOS.Tasks.Data;

namespace ColonyOS.Tasks.Services
{
    internal class TasksService : ITasksService
    {
        private readonly ILogger<TasksService> _logger;
        private readonly TasksDbContext _tasksDbContext;
        private readonly IEventPublisher _eventPublisher;

        public TasksService(ILogger<TasksService> logger,
            TasksDbContext tasksDbContext,
            IEventPublisher eventPublisher)
        {
            _logger = logger;
            _tasksDbContext = tasksDbContext;
            _eventPublisher = eventPublisher;
        }
    }
}
