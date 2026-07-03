using ColonyOS.Shared.Enums.ColonyResources;
using ColonyOS.Shared.Enums.Target;

namespace ColonyOS.Shared.Mappers
{
    public static class ResourceToSystemMapper
    {
        public static TargetSystemEnum Map(ColonyResourceTypeEnum resource)
        {
            return resource switch
            {
                ColonyResourceTypeEnum.Oxygen => TargetSystemEnum.OxygenGenerator,
                ColonyResourceTypeEnum.Water => TargetSystemEnum.WaterRecycler,
                ColonyResourceTypeEnum.Power => TargetSystemEnum.SolarArray,
                ColonyResourceTypeEnum.Food => TargetSystemEnum.FoodProduction,
                ColonyResourceTypeEnum.StructuralIntegrity => TargetSystemEnum.HabitatStructure,
                ColonyResourceTypeEnum.Radiation => TargetSystemEnum.Radiation,
                _ => throw new NotImplementedException($"No system mapping for {resource}")
            };
        }
    }
}
