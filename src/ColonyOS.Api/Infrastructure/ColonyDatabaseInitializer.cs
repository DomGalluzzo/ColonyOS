using ColonyOS.Alerts.Data;
using ColonyOS.Crew.Data;
using ColonyOS.Crew.Domain;
using ColonyOS.Shared.Enums.ColonyResources;
using ColonyOS.Shared.Enums.Crew;
using ColonyOS.State.Data;
using ColonyOS.State.Domain;
using ColonyOS.Tasks.Data;
using Microsoft.EntityFrameworkCore;

namespace ColonyOS.Server.Infrastructure
{
    public static class ColonyDatabaseInitializer
    {
        public static async Task InitializeColonyDatabasesAsync(this IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var services = scope.ServiceProvider;

            await services.GetRequiredService<AlertsDbContext>().Database.EnsureCreatedAsync();
            await services.GetRequiredService<TasksDbContext>().Database.EnsureCreatedAsync();

            var crewDbContext = services.GetRequiredService<CrewDbContext>();
            await crewDbContext.Database.EnsureCreatedAsync();
            await SeedCrewAsync(crewDbContext);

            var stateDbContext = services.GetRequiredService<StateDbContext>();
            await stateDbContext.Database.EnsureCreatedAsync();
            await SeedResourcesAsync(stateDbContext);
        }

        private static async Task SeedCrewAsync(CrewDbContext crewDbContext)
        {
            if (await crewDbContext.CrewMembers.AnyAsync())
                return;

            crewDbContext.CrewMembers.AddRange(
            [
                new ColonyCrewMember
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = "Ava Singh",
                    Role = CrewRoleEnum.Engineer,
                    Fatigue = 12m,
                    IsAvailable = true,
                    Skills =
                    [
                        CrewSkillEnum.ElectricalRepair,
                        CrewSkillEnum.LifeSupportSystems,
                        CrewSkillEnum.StructuralEngineering
                    ]
                },
                new ColonyCrewMember
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Name = "Marcus Hale",
                    Role = CrewRoleEnum.Technician,
                    Fatigue = 28m,
                    IsAvailable = true,
                    Skills =
                    [
                        CrewSkillEnum.MechanicalRepair,
                        CrewSkillEnum.Robotics,
                        CrewSkillEnum.EmergencyResponse
                    ]
                },
                new ColonyCrewMember
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Name = "Elena Petrov",
                    Role = CrewRoleEnum.Scientist,
                    Fatigue = 55m,
                    IsAvailable = true,
                    Skills =
                    [
                        CrewSkillEnum.ResearchAnalysis,
                        CrewSkillEnum.RadiationMitigation,
                        CrewSkillEnum.SoftwareSystems
                    ]
                },
                new ColonyCrewMember
                {
                    Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    Name = "Noah Brooks",
                    Role = CrewRoleEnum.Medic,
                    Fatigue = 85m,
                    IsAvailable = true,
                    Skills =
                    [
                        CrewSkillEnum.MedicalTreatment,
                        CrewSkillEnum.EmergencyResponse
                    ]
                },
                new ColonyCrewMember
                {
                    Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                    Name = "Sofia Alvarez",
                    Role = CrewRoleEnum.Botanist,
                    Fatigue = 5m,
                    IsAvailable = true,
                    Skills =
                    [
                        CrewSkillEnum.Agriculture,
                        CrewSkillEnum.ResourceOptimization
                    ]
                },
                new ColonyCrewMember
                {
                    Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
                    Name = "Daniel Cho",
                    Role = CrewRoleEnum.Commander,
                    Fatigue = 22m,
                    IsAvailable = true,
                    Skills =
                    [
                        CrewSkillEnum.EmergencyResponse,
                        CrewSkillEnum.Communications,
                        CrewSkillEnum.Navigation
                    ]
                }
            ]);

            await crewDbContext.SaveChangesAsync();
        }

        private static async Task SeedResourcesAsync(StateDbContext stateDbContext)
        {
            if (await stateDbContext.Resources.AnyAsync())
                return;

            stateDbContext.Resources.AddRange(
            [
                new ColonyResource
                {
                    Title = "Oxygen",
                    Percentage = 31m,
                    MinThreshold = 30m,
                    ResourceType = ColonyResourceTypeEnum.Oxygen,
                    ResourceDynamics = new ColonyResourceDynamics
                    {
                        BaseRatePerTick = 0.25m,
                        Trend = ColonyResourceTrendEnum.Decreasing,
                        TickInterval = TimeSpan.FromSeconds(15)
                    }
                },
                new ColonyResource
                {
                    Title = "Water",
                    Percentage = 75m,
                    MinThreshold = 40m,
                    ResourceType = ColonyResourceTypeEnum.Water,
                    ResourceDynamics = new ColonyResourceDynamics
                    {
                        BaseRatePerTick = 0.10m,
                        Trend = ColonyResourceTrendEnum.Decreasing,
                        TickInterval = TimeSpan.FromSeconds(5)
                    }
                },
                new ColonyResource
                {
                    Title = "Power",
                    Percentage = 20.01m,
                    MinThreshold = 20m,
                    ResourceType = ColonyResourceTypeEnum.Power,
                    ResourceDynamics = new ColonyResourceDynamics
                    {
                        BaseRatePerTick = 0.01m,
                        Trend = ColonyResourceTrendEnum.Decreasing,
                        TickInterval = TimeSpan.FromSeconds(30)
                    }
                },
                new ColonyResource
                {
                    Title = "Food",
                    Percentage = 100m,
                    MinThreshold = 40m,
                    ResourceType = ColonyResourceTypeEnum.Food,
                    ResourceDynamics = new ColonyResourceDynamics
                    {
                        BaseRatePerTick = 0.09m,
                        Trend = ColonyResourceTrendEnum.Decreasing,
                        TickInterval = TimeSpan.FromSeconds(2)
                    }
                },
                new ColonyResource
                {
                    Title = "Morale",
                    Percentage = 100m,
                    MinThreshold = 50m,
                    ResourceType = ColonyResourceTypeEnum.Morale,
                    ResourceDynamics = new ColonyResourceDynamics
                    {
                        BaseRatePerTick = 0.09m,
                        Trend = ColonyResourceTrendEnum.Decreasing,
                        TickInterval = TimeSpan.FromSeconds(35)
                    }
                },
                new ColonyResource
                {
                    Title = "Structural Integrity",
                    Percentage = 100m,
                    MinThreshold = 30m,
                    ResourceType = ColonyResourceTypeEnum.StructuralIntegrity,
                    ResourceDynamics = new ColonyResourceDynamics
                    {
                        BaseRatePerTick = 0.2m,
                        Trend = ColonyResourceTrendEnum.Decreasing,
                        TickInterval = TimeSpan.FromSeconds(20)
                    }
                },
                new ColonyResource
                {
                    Title = "Radiation",
                    Percentage = 0m,
                    MaxThreshold = 55m,
                    ResourceType = ColonyResourceTypeEnum.Radiation,
                    ResourceDynamics = new ColonyResourceDynamics
                    {
                        BaseRatePerTick = 0.05m,
                        Trend = ColonyResourceTrendEnum.Increasing,
                        TickInterval = TimeSpan.FromMinutes(2)
                    }
                }
            ]);

            await stateDbContext.SaveChangesAsync();
        }
    }
}
