using Newtonsoft.Json;
using System.Net.Http.Headers;
using TaskScheduler.Models;
using TaskScheduler.Utilities;

namespace TaskScheduler.Jobs
{
    public class DataSyncFlowProcessJob
    {
        private readonly AuthService _authService;
        private readonly HttpClient client;
        //private readonly IHttpClientFactory _httpClientFactory;
        public DataSyncFlowProcessJob(AuthService authService, IHttpClientFactory httpClientFactory)
        {
            //_httpClientFactory = httpClientFactory;
            _authService = authService;
            client = httpClientFactory.CreateClient();
        }

        public async Task ExecutePeriodicDataCounterUpdateMethod(string url, string rmsauthurl, string rms_uid, string rms_pw)
        {
            try
            {
                await ProcessLocationWiseSummaryData(url, rmsauthurl, rms_uid, rms_pw);

                Logger.LogResponse("ExecuteDemandNotePeningProcessMethod - execution Completed On " + DateTime.Now);
            }
            catch (HttpRequestException e)
            {
                // Handle any errors that occurred during the request
                Console.WriteLine($"Request error: {e.Message}");

                // Log the error to a daily log file
                Logger.LogResponse($"ExecuteDemandNotePeningProcessMethod Request error: {e.Message}");
            }
        }

        #region Private methods
        private async Task<HttpResponseMessage> ProcessLocationWiseSummaryData(string apiurl, string authurl, string uid, string pw)
        {
            var authResult = await _authService.GetAuthTokenAsync(authurl, uid, pw);
            // Add authorization header
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.Token);

            string apiUrl = apiurl + "api/ScheduleLog/GeneratePendingLocationWiseSummary";

            // Send a POST request to the API
            var content = new StringContent("", System.Text.Encoding.UTF8, "application/json");
            // Send a POST request to the API
            var response = await client.PostAsync(apiUrl, content);

            return response;
        }
        #endregion
    }
}
