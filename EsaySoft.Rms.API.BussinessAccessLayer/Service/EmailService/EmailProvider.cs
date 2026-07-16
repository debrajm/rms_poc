using EsaySoft.Rms.API.DataAccessLayer.Models.Email;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Integration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace EsaySoft.Rms.API.Service.Service.EmailService
{
    public class NotifyEmailProvider
    {
        private readonly NotifySettings _settings;
        private readonly ILogger<NotifyEmailProvider> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        private string? _cachedToken;
        private DateTime _tokenExpiry;

        public NotifyEmailProvider(
            IOptions<NotifySettings> settings,
            ILogger<NotifyEmailProvider> logger,
            IHttpClientFactory httpClientFactory)
        {
            _settings = settings?.Value ?? throw new ArgumentNullException(nameof(settings));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
        }

        /// <summary>
        /// Sends a single HTTP request to the Notify API
        /// </summary>
        public async Task SendAsync(EmailRequest request, string token, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var client = _httpClientFactory.CreateClient();
            var url = new Uri(new Uri(_settings.BaseUrl), _settings.SendEmailEndpoint);

            using var httpRequest = BuildHttpRequest(request, token, url);
            using var response = await client.SendAsync(httpRequest, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new ApplicationException(
                    $"Email provider returned failure status code {response.StatusCode}: {errorContent}");
            }
        }

        /// <summary>
        /// Gets a bearer token, using cached value if valid, otherwise generates or refreshes it
        /// </summary>
        public async Task<string> GetBearerToken(CancellationToken cancellationToken = default)
        {
            var client = _httpClientFactory.CreateClient();

            if (!string.IsNullOrWhiteSpace(_cachedToken) && DateTime.UtcNow < _tokenExpiry)
                return _cachedToken;

            bool needGenerate = string.IsNullOrWhiteSpace(_cachedToken);
            string url = needGenerate
                ? new Uri(new Uri(_settings.BaseUrl), _settings.TokenEndpoint).ToString()
                : new Uri(new Uri(_settings.BaseUrl), _settings.RefreshTokenEndpoint).ToString();

            object payload = needGenerate
                ? new
                {
                    Username = _settings.TokenCredential.Username,
                    Password = _settings.TokenCredential.Password,
                    DeviceID = _settings.TokenCredential.DeviceID
                }
                : new { Token = _cachedToken };

            var json = JsonSerializer.Serialize(payload);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(url, content, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("{Action} failed with status {StatusCode}", needGenerate ? "Token generation" : "Token refresh", response.StatusCode);
                throw new ApplicationException($"Failed to {(needGenerate ? "generate" : "refresh")} bearer token, status {response.StatusCode}");
            }

            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            using var doc = JsonDocument.Parse(responseJson);

            if (!doc.RootElement.TryGetProperty("AccessToken", out var tokenElement))
            {
                _logger.LogError("{Action} response missing 'AccessToken'", needGenerate ? "Token generation" : "Token refresh");
                throw new ApplicationException("Bearer token missing in response");
            }

            _cachedToken = tokenElement.GetString()?.Trim() ?? throw new ApplicationException("Bearer token is empty");

            // Set expiry
            if (doc.RootElement.TryGetProperty("ExpiresIn", out var expiresInElement) && expiresInElement.TryGetInt32(out int expiresInSeconds))
                _tokenExpiry = DateTime.UtcNow.AddSeconds(expiresInSeconds - 30); // buffer
            else
                _tokenExpiry = DateTime.UtcNow.AddMinutes(10);

            return _cachedToken;
        }

        private HttpRequestMessage BuildHttpRequest(EmailRequest request, string token, Uri requestUri)
        {
            var httpRequest = new HttpRequestMessage(HttpMethod.Post, requestUri);

            const string Method = "POST";
            string timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
            string path = requestUri.AbsolutePath;

            // ✅ Always JSON
            string jsonBody = JsonSerializer.Serialize(request);
            string bodySha = ComputeSHA256(jsonBody);

            string canonical = $"{Method}\n{path}\n{timestamp}\n{bodySha}";
            string signature = ComputeHmacSHA256(_settings.ApiKeySecret, canonical);

            httpRequest.Headers.Add("X-Api-Key", _settings.ApiKeyId);
            httpRequest.Headers.Add("X-Signature", signature);
            httpRequest.Headers.Add("X-Timestamp", timestamp);
            httpRequest.Headers.Add("X-Authorization", $"Bearer {token}");
            httpRequest.Headers.Add("X-Idempotency-Key", Guid.NewGuid().ToString());
            httpRequest.Headers.Add("X-Credential", _settings.Credential);

            httpRequest.Content = new StringContent(
                jsonBody,
                Encoding.UTF8,
                "application/json");

            return httpRequest;
        }

        private HttpContent BuildMultipartContent(EmailRequest request)
        {
            var form = new MultipartFormDataContent
        {
            { new StringContent(request.From ?? string.Empty), "from" },
            { new StringContent(string.Join(",", request.To)), "to" },
            { new StringContent(request.Subject ?? string.Empty), "subject" },
            { new StringContent(request.Body ?? string.Empty), "body" },
            { new StringContent(request.ContentType ?? "Text"), "contentType" }
        };

            if (request.Cc?.Any() == true)
                form.Add(new StringContent(string.Join(",", request.Cc)), "cc");

            if (request.Bcc?.Any() == true)
                form.Add(new StringContent(string.Join(",", request.Bcc)), "bcc");

            if (request.Attachments?.Any() == true)
            {
                foreach (var attachment in request.Attachments)
                {
                    var fileBytes = Convert.FromBase64String(attachment.Base64);
                    var fileContent = new ByteArrayContent(fileBytes);
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(attachment.ContentType);
                    form.Add(fileContent, "attachments", attachment.Name);
                }
            }

            return form;
        }

        private string ComputeSHA256(string data)
        {
            return ComputeSHA256(Encoding.UTF8.GetBytes(data));
        }

        private string ComputeSHA256(byte[] data)
        {
            using var sha = SHA256.Create();
            var hash = sha.ComputeHash(data);
            return Convert.ToHexString(hash).ToLower();
        }

        static string ComputeHmacSHA256(string secret, string canonical)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret ?? ""));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(canonical ?? ""));
            return Convert.ToBase64String(hash);
        }
    }
}
