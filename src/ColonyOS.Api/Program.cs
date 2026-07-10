using ColonyOS.Server.Hubs;
using ColonyOS.Server.Services;
using ColonyOS.Server.Workers;
using ColonyOS.Server.Services.Interfaces;
using ColonyOS.State;
using ColonyOS.EventBus;
using ColonyOS.Tasks;
using ColonyOS.Alerts;
using ColonyOS.Crew;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy
            .WithOrigins("http://localhost:64030")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddHostedService<ColonyDashboardBroadcastWorker>();
builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddSingleton<IAlertsService, AlertsService>();
builder.Services.AddSingleton<IColonyStateService, ColonyStateService>();
builder.Services.AddSingleton<IColonySimulationService, ColonySimulationService>();
builder.Services.AddHostedService<ColonySimulationWorker>();
builder.Services.AddSingleton<ITaskService, TaskService>();
builder.Services.AddSingleton<ICrewService, CrewService>();
builder.Services.AddSingleton<IResourceThresholdBreachTaskHandler, ResourceThresholdBreachTaskHandler>();
builder.Services.AddSingleton<IEventPublisherService, EventPublisherService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAngular");

app.UseAuthorization();

builder.Services
    .AddAlertsModule(app.Configuration)
    .AddCrewModule(app.Configuration)
    .AddStateModule(app.Configuration)
    .AddTasksModule(app.Configuration)
    .AddEventBus();

app.MapControllers();
app.MapHub<ColonyDashboardHub>("/hubs/colony-dashboard");

app.Run();

public partial class Program;