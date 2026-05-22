using System.Text.Json;
using System.Text.Json.Serialization;
using ColonyOS.ColonyStateService.Models.ColonyState;
using ColonyOS.Contracts.Models.Requests;
using ColonyOS.Contracts.Models.Alerts;
using ColonyOS.Contracts.Models.Tasks;
using ColonyOS.Gateway.Constants;

namespace ColonyOS.Gateway.Services
{
    public class ColonyStateGatewayClient : IColonyStateGatewayClient
    {
        private readonly HttpClient _httpClient;
        private static readonly JsonSerializerOptions _jsonSerializerOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters =
            {
                new JsonStringEnumConverter()
            }
        };

        public ColonyStateGatewayClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ColonyState> GetCurrentStateAsync(CancellationToken cancellationToken)
        {
            var response = await _httpClient.GetAsync(MicroserviceConstants.Routes.ColonyState, cancellationToken);
            response.EnsureSuccessStatusCode();

            var colonyState = await response.Content.ReadFromJsonAsync<ColonyState>(_jsonSerializerOptions, cancellationToken);

            return colonyState ?? throw new InvalidOperationException("Colony state response was empty.");

        }

        public async Task<IReadOnlyCollection<Alert>> GetAlertsAsync(CancellationToken cancellationToken)
        {
            var response = await _httpClient.GetAsync(MicroserviceConstants.Routes.Alerts, cancellationToken);
            response.EnsureSuccessStatusCode();

            var alerts = await response.Content.ReadFromJsonAsync<List<Alert>>(_jsonSerializerOptions, cancellationToken);

            return alerts ?? new List<Alert>();
        }

        public async Task<bool> AcknowledgeAlertAsync(Guid alertId, CancellationToken cancellationToken)
        {
            var response = await _httpClient.PostAsync($"{MicroserviceConstants.Routes.Alerts}/{alertId}/acknowledge", null, cancellationToken);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return false;

            response.EnsureSuccessStatusCode();
            return true;
        }

        public async Task<IReadOnlyList<TaskItem>> GetActiveTasksAsync(CancellationToken cancellationToken)
        {
            var response = await _httpClient.GetAsync($"{MicroserviceConstants.Routes.Tasks}", cancellationToken);
            response.EnsureSuccessStatusCode();

            var tasks = await response.Content.ReadFromJsonAsync<List<TaskItem>>(_jsonSerializerOptions, cancellationToken);

            return tasks ?? new List<TaskItem>();
        }

        public async Task<TaskItem> CreateTaskAsync(CreateTaskRequest request, CancellationToken cancellationToken)
        {
            var response = await _httpClient.PostAsJsonAsync($"{MicroserviceConstants.Routes.Tasks}", request, cancellationToken);

            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadFromJsonAsync<TaskItem>(_jsonSerializerOptions, cancellationToken);
            return content ?? throw new InvalidOperationException("Create task response was empty.");
        }

        public async Task<TaskItem?> UpdateTaskStatusAsync(UpdateTaskStatusRequest taskStatusRequest, CancellationToken cancellationToken)
        {
            var response = await _httpClient.PatchAsJsonAsync($"{MicroserviceConstants.Routes.Tasks}/status", taskStatusRequest, cancellationToken);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadFromJsonAsync<TaskItem>(_jsonSerializerOptions, cancellationToken);

            return content;
        }

        public async Task<TaskItem?> AssignCrewToTaskAsync(AssignCrewToTaskRequest request, CancellationToken cancellationToken)
        {
            var response = await _httpClient.PostAsJsonAsync($"{MicroserviceConstants.Routes.Tasks}/{request.TaskId}/assign-crew", request, cancellationToken);
            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                return null;

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadFromJsonAsync<TaskItem>(_jsonSerializerOptions, cancellationToken);

            return content;
        }

        public async Task<bool> ReleaseCrewFromTaskAsync(Guid taskId, CancellationToken cancellationToken)
        {
            var response = await _httpClient.PostAsync($"{MicroserviceConstants.Routes.Tasks}/{taskId}/release-crew", null, cancellationToken);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return false;

            response.EnsureSuccessStatusCode();
            return true;
        }

        public async Task<bool> BeginCrewRecoveryAsync(Guid crewId, CancellationToken cancellationToken)
        {
            var response = await _httpClient.PostAsync($"{MicroserviceConstants.Routes.CrewMembers}/{crewId}/begin-recovery", null, cancellationToken);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return false;

            response.EnsureSuccessStatusCode();
            return true;
        }
    }
}
