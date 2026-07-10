using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ColonyOS.Crew.Data;
using ColonyOS.EventBus;
using Microsoft.Extensions.Logging;

namespace ColonyOS.Crew.Services
{
    internal class CrewService : ICrewService
    {
        private readonly ILogger<CrewService> _logger;
        private readonly CrewDbContext _crewDbContext;
        private readonly IEventPublisher _eventPublisher;

        public CrewService(ILogger<CrewService> logger, CrewDbContext crewDbContext, IEventPublisher eventPublisher)
        {
            _logger = logger;
            _crewDbContext = crewDbContext;
            _eventPublisher = eventPublisher;
        }
    }
}
