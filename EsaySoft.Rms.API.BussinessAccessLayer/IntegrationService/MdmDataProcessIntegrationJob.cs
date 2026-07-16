using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Integration;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Service.IService.BackgroundService;
using EsaySoft.Rms.API.Service.IService.Transaction;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace EsaySoft.Rms.API.Service.IntegrationService
{
    public class MdmDataProcessIntegrationJob : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<MdmDataProcessIntegrationJob> _logger;
        private readonly IMdmDataProcessService _queue;
        private readonly IConfiguration _configuration;
        private readonly string _MBCUrl;
        private readonly string _GetCountbyDateMethod;
        private readonly string _GetDetailsMethod;
        private readonly string _GetDetailsByDateMethod;
        private readonly string _AuthorizeMethod;
        private readonly long _traceID = DateTime.Now.Ticks;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly MDMSettings _mdmSettings;

        public MdmDataProcessIntegrationJob(ILogger<MdmDataProcessIntegrationJob> logger, IServiceScopeFactory scopeFactory, IConfiguration configuration,
            IMdmDataProcessService queue, IHttpClientFactory httpClientFactory, IOptions<MDMSettings> options)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
            _configuration = configuration;
            _MBCUrl = configuration["RMSAuthSettings:APIUrl"]!;
            _GetCountbyDateMethod = configuration["Settings:Mdm_GetCountByDate"]!;
            _GetDetailsMethod = configuration["Settings:Mdm_GetDetails"]!;
            _GetDetailsByDateMethod = configuration["Settings:Mdm_GetDetailsByDate"]!;
            _AuthorizeMethod = configuration["Settings:Mdm_Authorize"]!;
            _queue = queue;
            _httpClientFactory = httpClientFactory;
            _mdmSettings = options.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("MDM background service started.");

            var tasks = new List<Task>();

            if (_mdmSettings == null || _mdmSettings.Jobs == null || !_mdmSettings.Jobs.Any())
            {
                _logger.LogError("MDM settings are not configured properly.");
                return;
            }

            foreach (var job in _mdmSettings.Jobs)
            {
                if (!job.Value.Enabled)
                {
                    _logger.LogInformation("{JobName} is disabled.", job.Key);
                    continue;
                }

                tasks.Add(RunScheduledJobAsync(
                    job.Key,
                    job.Value.IntervalInMinutes,
                    stoppingToken));
            }

            await Task.WhenAll(tasks);
        }

        private async Task RunScheduledJobAsync(string jobName, int intervalInMinutes, CancellationToken stoppingToken)
        {
            var interval = intervalInMinutes > 0
                ? TimeSpan.FromMinutes(intervalInMinutes)
                : TimeSpan.FromMinutes(30); // default fallback

            _logger.LogInformation("{JobName} started with interval {Interval} minutes.",
                jobName, interval.TotalMinutes);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    switch (jobName)
                    {
                        case "MeterReading":
                            //await RunMeterreadingJob(1, stoppingToken);
                            break;

                        case "ConsumerReading":
                            //await RunMeterSyncJob(stoppingToken);
                            break;

                        default:
                            _logger.LogWarning("Unknown job: {JobName}", jobName);
                            break;
                    }
                }
                catch (OperationCanceledException)
                {
                    // graceful shutdown
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in job {JobName}", jobName);
                }

                await Task.Delay(interval, stoppingToken);
            }
        }


        public async Task RunMeterreadingJob(int jobId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Job {JobId} started.", jobId);

            string token = await GetBearerToken(cancellationToken);

            if (string.IsNullOrWhiteSpace(token))
            {
                _logger.LogError("Job {JobId} failed: Bearer token is empty.", jobId);
                return;
            }

            var response = await GetConsumerMeterReadingsAsync(token, cancellationToken);
            if (response == null || !response.Succeeded)
            {
                _logger.LogError("Job {JobId} failed: Unable to retrieve meter readings.", jobId);
                return;
            }

            await SaveReadingsToDbAsync(response.Data);

            _logger.LogInformation("Job {JobId} completed successfully.", jobId);
        }

        private async Task<string> GetBearerToken(CancellationToken cancellationToken)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var tokenUrl = _mdmSettings.TokenUrl;
                var userId = _mdmSettings.Credentials.UserId;
                var password = _mdmSettings.Credentials.Password;

                if (string.IsNullOrWhiteSpace(tokenUrl) || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(password))
                {
                    _logger.LogError("Token URL or credentials are not configured properly.");
                    return null!;
                }

                var loginPayload = new
                {
                    username = userId ?? "esya",
                    password = password ?? "esyapassword"
                };

                var payloadJson = JsonSerializer.Serialize(loginPayload);
                var content = new StringContent(payloadJson, Encoding.UTF8, "application/json");

                _logger.LogInformation("Requesting token via POST {TokenUrl}", tokenUrl);

                var response = await client.PostAsync(tokenUrl, content, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Token request failed. Status: {Status}", response.StatusCode);
                    return null;
                }

                var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);


                using var doc = JsonDocument.Parse(responseJson);
                string? token = doc.RootElement.GetProperty("token").GetString();
                return token;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to parse token response");
                return null;
            }
        }

        private async Task<ApiResponse?> GetConsumerMeterReadingsAsync(string token, CancellationToken cancellationToken)
        {
            var baseUrl = _mdmSettings.BaseUrl;
            //string url = $"{baseUrl}/api/ScheduleClient/client/GetDetails";
            string url = $"{baseUrl}/api/ScheduleClient/client/GetDetailsByDate";
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                _logger.LogError("Base URL is not configured properly.");
                return null;
            }

            var client = _httpClientFactory.CreateClient();

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            //var body = new
            //{
            //    profile = "monthly",
            //    startId = 0,
            //    limit = 700
            //};

            var body = new
            {
                profile = "monthly",
                startDate = "2025-07-01",
                endDate = "2025-07-30",
                consumerId = (string?)null
            };

            var json = JsonSerializer.Serialize(body);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

            _logger.LogInformation("Calling GetDetails API: {Url}", url);

            var response = await client.PostAsync(url, httpContent, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("GetDetails failed with status {Status}", response.StatusCode);
                return null;
            }
            else
            {
                var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogInformation("GetDetails response: {Response}", responseJson);
                return JsonSerializer.Deserialize<ApiResponse>(responseJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
        }

        public async Task SaveReadingsToDbAsync(List<TransTConsumptionMonthlyModel> data)
        {
            using var scope = _scopeFactory.CreateScope();
            var meterReadingRepository = scope.ServiceProvider.GetRequiredService<IMeterReadingService>();
            await meterReadingRepository.SaveMeterReadingsAsync(data);
        }
    }

    public class ApiResponse
    {
        public bool Succeeded { get; set; }
        public string Message { get; set; }
        public List<TransTConsumptionMonthlyModel> Data { get; set; }
    }
}
