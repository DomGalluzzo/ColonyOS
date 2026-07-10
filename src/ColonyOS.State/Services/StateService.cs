using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ColonyOS.EventBus;
using ColonyOS.State.Data;

namespace ColonyOS.State.Services
{
    internal class StateService : IStateService
    {
        private readonly ILogger<StateService> _logger;
        private readonly StateDbContext _stateDbContext;
        private readonly IEventPublisher _eventPublisher;

        public StateService(ILogger<StateService> logger,
            StateDbContext stateDbContext,
            IEventPublisher eventPublisher)
        {
            _logger = logger;
            _stateDbContext = stateDbContext;
            _eventPublisher = eventPublisher;
        }
    }
}
