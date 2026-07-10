using ColonyOS.Alerts;
using ColonyOS.Crew;
using ColonyOS.EventBus;
using ColonyOS.Server.Hubs;
using ColonyOS.Server.Infrastructure;
using ColonyOS.Server.Services;
using ColonyOS.Server.Services.Interfaces;
using ColonyOS.Server.Workers;
using ColonyOS.State;
using ColonyOS.Tasks;

SQLitePCL.Batteries.Init();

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

builder.Services
    .AddEventBus()
    .AddAlertsModule(builder.Configuration)
    .AddCrewModule(builder.Configuration)
    .AddStateModule(builder.Configuration)
    .AddTasksModule(builder.Configuration);

builder.Services.AddScoped<IColonyStateService, ColonyStateService>();

builder.Services.AddHostedService<ColonyDashboardBroadcastWorker>();
builder.Services.AddHostedService<ColonySimulationWorker>();
builder.Services.AddControllers();
builder.Services.AddSignalR();

var app = builder.Build();

await app.Services.InitializeColonyDatabasesAsync();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAngular");

app.UseAuthorization();

app.MapControllers();
app.MapHub<ColonyDashboardHub>("/hubs/colony-dashboard");

app.Run();

public partial class Program;
