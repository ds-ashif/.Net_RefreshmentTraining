using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using MonolithAPI.Services.Interfaces;

namespace MonolithAPI.Services.Implementations
{
    /// <summary>
    /// Typed HTTP client that handles all outbound calls from MonolithAPI to WorkflowService.
    /// Registered via AddHttpClient in Program.cs — the DI container manages the HttpClient
    /// lifecycle, which prevents socket exhaustion from manual HttpClient instantiation.
    /// </summary>
    public class WorkflowServiceClient : IWorkflowServiceClient
    {
        #region Fields

        private readonly HttpClient _httpClient;
        private readonly ILogger<WorkflowServiceClient> _logger;

        #endregion

        #region Constructor

        public WorkflowServiceClient(
            HttpClient httpClient,
            ILogger<WorkflowServiceClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public async Task<bool> InitialiseWorkflowAsync(
            int productId, string createdBy, string bearerToken)
        {
            // Forward the original caller's JWT so WorkflowService can validate it.
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", bearerToken);

            var payload = new { productId, createdBy };
            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json");

            try
            {
                var response = await _httpClient.PostAsync("api/workflow/products", content);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation(
                        "WorkflowService: workflow record initialised for product {ProductId}.",
                        productId);
                    return true;
                }

                // WorkflowService responded but with a non-success status.
                // Log it and continue — product is already saved.
                var error = await response.Content.ReadAsStringAsync();
                _logger.LogWarning(
                    "WorkflowService returned {StatusCode} for product {ProductId}. Body: {Error}",
                    response.StatusCode, productId, error);

                return false;
            }
            catch (HttpRequestException ex)
            {
                // WorkflowService is unreachable. Product creation still succeeds.
                // The workflow record will need to be created manually via the
                // POST /api/workflow/products endpoint in WorkflowService Swagger.
                _logger.LogError(ex,
                    "WorkflowService unreachable. " +
                    "Workflow record NOT created for product {ProductId}.",
                    productId);
                return false;
            }
        }

        #endregion
    }
}
