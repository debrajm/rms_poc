using Newtonsoft.Json;
using System.Text;
using System.Text.Json;
using TaskScheduler.Utilities;

namespace TaskScheduler.Jobs
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AuthService> _logger;
        private string? _accessToken;
        private string? _crm_accessToken;
        private string? _utilityName;
        private int? _utilityId;
        private DateTime _expiresAt;
        private DateTime _crm_expiresAt;

        public AuthService(ILogger<AuthService> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<AuthResult> GetAuthTokenAsync(string authUrl, string uid, string pw)
        {
            if (!string.IsNullOrEmpty(_accessToken) && DateTime.UtcNow < _expiresAt)
                return new AuthResult { Token = _accessToken, UtilityName = _utilityName };

            //var client = _httpClientFactory.CreateClient();

            var payload = new
            {
                userName = uid,
                password = pw
            };
            try
            {
                // Get json content
                var jsonContent = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(authUrl, jsonContent);

                if (!response.IsSuccessStatusCode)
                {
                    Logger.LogResponse("Failed to login. Status Code: {StatusCode}" + response.StatusCode);
                    return null;
                }
                response.EnsureSuccessStatusCode();

                // Get access token
                var result = await response.Content.ReadFromJsonAsync<JsonElement>();
                _accessToken = result.GetProperty("data").GetProperty("token").GetProperty("token").GetString();
                _utilityName = result.GetProperty("data").GetProperty("utilityName").GetString();
                _utilityId = result.GetProperty("data").GetProperty("utilityId").GetInt32();

                int expiresIn = result.GetProperty("data").GetProperty("token").GetProperty("expireDateTime").GetDateTime().Minute; // optional
                _expiresAt = DateTime.UtcNow.AddSeconds(expiresIn + 60); // buffer of 1 minute
                _logger.LogInformation("Get Access Token: ", _accessToken.ToString());
                _logger.LogInformation("Get Utility Name: ", _utilityName.ToString());

                return new AuthResult { Token = _accessToken, UtilityName = _utilityName, UtilityId = _utilityId };
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Exception occurred while calling ValidateLoginUser");
                Logger.LogResponse($"Exception occurred while calling ValidateLoginUser: {ex.Message}");
                return null;
            }
        }

        public async Task<AuthResult> GetCRMAuthTokenAsync(string authUrl, string uid, string pw)
        {
            if (!string.IsNullOrEmpty(_crm_accessToken) && DateTime.UtcNow < _crm_expiresAt)
                return new AuthResult { Token = _crm_accessToken };

            //var client = _httpClientFactory.CreateClient();

            var payload = new
            {
                userName = uid,
                password = pw
            };
            try
            {
                // Get json content
                var jsonContent = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(authUrl, jsonContent);

                if (!response.IsSuccessStatusCode)
                {
                    Logger.LogResponse("Failed to login. Status Code: {StatusCode}" + response.StatusCode);
                    return null;
                }
                response.EnsureSuccessStatusCode();

                // Get access token
                var result = await response.Content.ReadFromJsonAsync<JsonElement>();
                _crm_accessToken = result.GetProperty("data").GetProperty("token").GetProperty("token").GetString();
                
                int expiresIn = result.GetProperty("data").GetProperty("token").GetProperty("expireDateTime").GetDateTime().Minute; // optional
                _crm_expiresAt = DateTime.UtcNow.AddSeconds(expiresIn + 60);

                return new AuthResult { Token = _crm_accessToken };
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Exception occurred while calling ValidateLoginUser");
                Logger.LogResponse($"Exception occurred while calling ValidateLoginUser: {ex.Message}");
                return null;
            }
        }
        public class AuthResult
        {
            public string? Token { get; set; }
            public string? UtilityName { get; set; }
            public int? UtilityId { get; set; }
        }
    }
}
