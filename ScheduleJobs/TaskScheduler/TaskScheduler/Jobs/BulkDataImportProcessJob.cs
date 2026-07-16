using System.Net.Http.Headers;
using TaskScheduler.Utilities;

namespace TaskScheduler.Jobs
{
    public class BulkDataImportProcessJob
    {
        private  readonly AuthService _authService;
        private readonly HttpClient client;
        //private  readonly IHttpClientFactory _httpClientFactory;

        public BulkDataImportProcessJob(AuthService authService, IHttpClientFactory httpClientFactory)
        {
            //_httpClientFactory = httpClientFactory;
            _authService = authService;
            client = httpClientFactory.CreateClient();
        }
        public async Task ExecuteConsumerDataProcessMethod(string url, string authurl, string uid, string pw)
        {
            //using (HttpClient client = new HttpClient())
            //{
                try
                {
                    // Get Access token
                    var authResult = await _authService.GetAuthTokenAsync(authurl, uid, pw);
                    // Add authorization header
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.Token);

                    Logger.LogResponse("ExecuteConsumerDataProcessMethod - execution started on " + DateTime.Now);

                    string apiUrl = url + "api/ConsumerInfo/ConsumerDumpDataInsertion"; 
                    
                    // Send a POST request to the API
                    var content = new StringContent("", System.Text.Encoding.UTF8, "application/json");
                    // Send a POST request to the API
                    var response = await client.PostAsync(apiUrl, content);

                    if (!response.IsSuccessStatusCode)
                    {
                        var error = await response.Content.ReadAsStringAsync();
                        Logger.LogResponse(error);
                        return;
                    }

                    // Check if the status code is 405
                    if (response.StatusCode == System.Net.HttpStatusCode.MethodNotAllowed)
                    {
                        string errorMessage = $"Error 405: Method Not Allowed for URL: {apiUrl}";
                        Console.WriteLine(errorMessage);
                        Logger.LogResponse(errorMessage);
                        return;
                    }

                    // Ensure the request was successful
                    response.EnsureSuccessStatusCode();

                    // Read the response content
                    string responseBody = await response.Content.ReadAsStringAsync();

                    // Process the response content
                    Console.WriteLine(responseBody);

                    // Log the response content to a daily log file
                    Logger.LogResponse(responseBody);

                    Logger.LogResponse("ExecuteConsumerDataProcessMethod - execution Completed On " + DateTime.Now);
                }
                catch (HttpRequestException e)
                {
                    // Handle any errors that occurred during the request
                    Console.WriteLine($"Request error: {e.Message}");

                    // Log the error to a daily log file
                    Logger.LogResponse($"ExecuteConsumerDataProcessMethod Request error: {e.Message}");
                }
            //}
        }
        
        public async Task ExecuteConsumerDumpDataInsertMethod(string url, string authurl, string uid, string pw)
        {
            try
            {
                // Get Access token
                var authResult = await _authService.GetAuthTokenAsync(authurl, uid, pw);
                // Add authorization header
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.Token);

                Logger.LogResponse("ExecuteConsumerDumpDataProcessMethod - execution started on " + DateTime.Now);

                string apiUrl = string.Format("{0}api/Import/PostConsumerDataFromCSV?utilityType={1}", url, authResult.UtilityName);

                // Send a POST request to the API
                var content = new StringContent("", System.Text.Encoding.UTF8, "application/json");
                // Send a POST request to the API
                var response = await client.PostAsync(apiUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Logger.LogResponse(error);
                    return;
                }

                // Check if the status code is 405
                if (response.StatusCode == System.Net.HttpStatusCode.MethodNotAllowed)
                {
                    string errorMessage = $"Error 405: Method Not Allowed for URL: {apiUrl}";
                    Console.WriteLine(errorMessage);
                    Logger.LogResponse(errorMessage);
                    return;
                }

                // Ensure the request was successful
                response.EnsureSuccessStatusCode();

                // Read the response content
                string responseBody = await response.Content.ReadAsStringAsync();

                // Process the response content
                Console.WriteLine(responseBody);

                // Log the response content to a daily log file
                Logger.LogResponse(responseBody);

                Logger.LogResponse("ExecuteConsumerDumpDataProcessMethod - execution Completed On " + DateTime.Now);
            }
            catch (HttpRequestException e)
            {
                // Handle any errors that occurred during the request
                Console.WriteLine($"Request error: {e.Message}");

                // Log the error to a daily log file
                Logger.LogResponse($"ExecuteConsumerDumpDataProcessMethod Request error: {e.Message}");
            }
        }
        
        
        
    }
}
