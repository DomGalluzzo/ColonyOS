using ColonyOS.Contracts.Enums.ColonyResources;
using ColonyOS.Contracts.Enums.Crew;

namespace ColonyOS.Contracts.Mappers
{
    public static class ResourceToCrewSkillMapper
    {
        public static IReadOnlyCollection<CrewSkillEnum> Map(ColonyResourceTypeEnum resourceType)
        {
            return resourceType switch
            {
                ColonyResourceTypeEnum.Oxygen =>
                [
                    CrewSkillEnum.LifeSupportSystems,
                    CrewSkillEnum.MechanicalRepair,
                    CrewSkillEnum.ElectricalRepair
                ],

                ColonyResourceTypeEnum.Power =>
                [
                    CrewSkillEnum.ElectricalRepair,
                    CrewSkillEnum.ResourceOptimization
                ],

                ColonyResourceTypeEnum.Water =>
                [
                    CrewSkillEnum.MechanicalRepair,
                    CrewSkillEnum.LifeSupportSystems,
                    CrewSkillEnum.ResourceOptimization
                ],

                ColonyResourceTypeEnum.Food =>
                [
                    CrewSkillEnum.Agriculture,
                    CrewSkillEnum.ResourceOptimization
                ],

                ColonyResourceTypeEnum.StructuralIntegrity =>
                [
                    CrewSkillEnum.StructuralEngineering,
                    CrewSkillEnum.MechanicalRepair
                ],

                ColonyResourceTypeEnum.Radiation =>
                [
                    CrewSkillEnum.RadiationMitigation,
                    CrewSkillEnum.EmergencyResponse
                ],

                ColonyResourceTypeEnum.Morale =>
                [
                    CrewSkillEnum.MedicalTreatment,
                    CrewSkillEnum.EmergencyResponse
                ],

                _ => []
            };
        }
    }
}