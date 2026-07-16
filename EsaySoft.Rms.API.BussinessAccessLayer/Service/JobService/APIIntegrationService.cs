using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.Service.IService.Job;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace EsaySoft.Rms.API.Service.Service.JobService
{
    public class APIIntegrationService : IAPIIntegrationService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly APIAuthSettings _settings;
        private readonly ILogger<APIIntegrationService> _logger;

        // Simple in-memory token caching
        private string? _accessToken;
        private DateTime _expiresAt = DateTime.MinValue;
        private readonly SemaphoreSlim _tokenLock = new SemaphoreSlim(1, 1);

        public APIIntegrationService(IHttpClientFactory httpClientFactory, IOptions<APIAuthSettings> options, ILogger<APIIntegrationService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _settings = options.Value;
            _logger = logger;
        }

        public async Task<string?> GetAccessTokenAsync(CancellationToken cancellationToken = default)
        {
            // return cached token if still valid (with 30s safety margin)
            if (!string.IsNullOrEmpty(_accessToken) && _expiresAt > DateTime.UtcNow.AddSeconds(30))
                return _accessToken;

            await _tokenLock.WaitAsync(cancellationToken);
            try
            {
                if (!string.IsNullOrEmpty(_accessToken) && _expiresAt > DateTime.UtcNow.AddSeconds(30))
                    return _accessToken;

                using var client = _httpClientFactory.CreateClient();
                var payload = new
                {
                    userName = _settings.Credentials.UserId,
                    password = _settings.Credentials.Password
                };

                // Get json content
                var jsonContent = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

                var response = await client.PostAsync(_settings.UserAuthenticationUrl, jsonContent, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    var text = await response.Content.ReadAsStringAsync(cancellationToken);
                    _logger.LogWarning("API auth failed: {Status} {Response}", response.StatusCode, text);
                    return null;
                }

                string? token = null;
                int expiresInSeconds = 0;

                // Get access token
                var result = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);

                token = result.GetProperty("data").GetProperty("token").GetProperty("token").GetString();
                expiresInSeconds = result.GetProperty("data").GetProperty("token").GetProperty("expireDateTime").GetDateTime().Minute; // optional

                if (string.IsNullOrEmpty(token))
                {
                    _logger.LogWarning("Unable to extract access token from authentication response. Raw response: {Raw}", await response.Content.ReadAsStringAsync(cancellationToken));
                    return null;
                }

                _accessToken = token;
                _expiresAt = expiresInSeconds > 0
                    ? DateTime.UtcNow.AddSeconds(expiresInSeconds)
                    : DateTime.UtcNow.AddMinutes(5); // default lifetime

                return _accessToken;
            }
            finally
            {
                _tokenLock.Release();
            }
        }

        public async Task<dynamic> InvokeAsync(string apiUrl, string apiMethod, object? body = null, CancellationToken cancellationToken = default)
        {
            HttpMethod method = GetHttpMethod(apiMethod);
            var token = await GetAccessTokenAsync(cancellationToken);
            if (string.IsNullOrEmpty(token))
                throw new InvalidOperationException("Unable to obtain access token.");

            var client = _httpClientFactory.CreateClient("CrmsApiClient");

            // If apiUrl is absolute use it; otherwise combine with configured APIUrl
            var requestUri = Uri.TryCreate(apiUrl, UriKind.Absolute, out var absolute) ? absolute : new Uri(new Uri(_settings.APIUrl), apiUrl);

            using var request = new HttpRequestMessage(method, requestUri);

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            if (body != null)
            {
                var json = JsonConvert.SerializeObject(body);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            var response = await client.SendAsync(request, cancellationToken);

            // Safely read and parse response content
            if (response.Content == null)
                return null;

            var result = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);

            var finalData = await response.Content.ReadAsStringAsync(cancellationToken);
            var _response = JsonConvert.DeserializeObject<APIDataResponse>(finalData);
            return _response != null ? _response.data : null;
        }

        private HttpMethod GetHttpMethod(string apiMethod)
        {
            return apiMethod.ToUpper() switch
            {
                "GET" => HttpMethod.Get,
                "POST" => HttpMethod.Post,
                "PUT" => HttpMethod.Put,
                "DELETE" => HttpMethod.Delete,
                "PATCH" => HttpMethod.Patch,
                _ => throw new ArgumentException($"Unsupported HTTP method: {apiMethod}")
            };
        }
    }
}
