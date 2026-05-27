using ColonyOS.ColonyStateService.Rules;
using ColonyOS.ColonyStateService.Rules.Interfaces;
using ColonyOS.ColonyStateService.Services;
using ColonyOS.ColonyStateService.Services.Interfaces;
using ColonyOS.ColonyStateService.Workers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IAlertsService, AlertsService>();
builder.Services.AddSingleton<IColonyStateService, ColonyStateService>();
builder.Services.AddSingleton<IColonySimulationService, ColonySimulationService>();
builder.Services.AddHostedService<ColonySimulationWorker>();
builder.Services.AddSingleton<ITaskService, TaskService>();
builder.Services.AddSingleton<ICrewMemberService, CrewMemberService>();
builder.Services.AddSingleton<IResourceThresholdBreachTaskHandler, ResourceThresholdBreachTaskHandler>();
builder.Services.AddSingleton<IEventPublisherService, EventPublisherService>();
builder.Services.AddSingleton<ICrewAssignmentRule, CrewMustBeAvailableRule>();
builder.Services.AddSingleton<ICrewAssignmentRule, CrewMustHaveRequiredSkillRule>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }