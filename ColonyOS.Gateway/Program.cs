using ColonyOS.Server.Hubs;
using ColonyOS.Server.Constants;
using ColonyOS.Server.Services;
using ColonyOS.Server.Workers;
using ColonyOS.Server.Services.Interfaces;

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

var colonyStateBaseUrl =
    builder.Configuration[$"Services:{MicroserviceConstants.Services.ColonyState}:BaseUrl"]
    ?? throw new InvalidOperationException(
        $"Configuration value Services:{MicroserviceConstants.Services.ColonyState}:BaseUrl is required.");

builder.Services.AddHttpClient<IColonyStateGatewayClient, ColonyStateGatewayClient>(client =>
{
    client.BaseAddress = new Uri(colonyStateBaseUrl);
});

builder.Services.AddHostedService<ColonyDashboardBroadcastWorker>();
builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddSingleton<IAlertsService, AlertsService>();
builder.Services.AddSingleton<IColonyStateService, ColonyStateService>();
builder.Services.AddSingleton<IColonySimulationService, ColonySimulationService>();
builder.Services.AddHostedService<ColonySimulationWorker>();
builder.Services.AddSingleton<ITaskService, TaskService>();
builder.Services.AddSingleton<ICrewMemberService, CrewMemberService>();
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


app.MapControllers();
app.MapHub<ColonyDashboardHub>("/hubs/colony-dashboard");

app.Run();

public partial class Program;