using ColonyOS.Server.Models.ColonyState;

namespace ColonyOS.Server.Services.Interfaces
{
    public interface IColonySimulationService
    {
        void ProcessSimulationTick(ColonyState colonyState);
    }
}
