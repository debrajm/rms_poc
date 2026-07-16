using Newtonsoft.Json;
using System.Net.Http.Headers;
using TaskScheduler.Models;
using TaskScheduler.Utilities;

namespace TaskScheduler.Jobs
{
    public class ScheduleLogProcessJob
    {
        private readonly AuthService _authService;
        //private readonly IHttpClientFactory _httpClientFactory;
        private readonly HttpClient client;

        // Inject AuthService into the constructor
        public ScheduleLogProcessJob(AuthService authService, IHttpClientFactory httpClientFactory)
        {
            _authService = authService;
            //_httpClientFactory = httpClientFactory;
            client = httpClientFactory.CreateClient();
        }
        public async Task ExecuteScheduleLogProcessMethod(string url, string authurl, string uid, string pw)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // Get Access token
                    var authResult = await _authService.GetAuthTokenAsync(authurl, uid, pw);
                    // Add authorization header
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.Token);

                    Logger.LogResponse("ExecuteScheduleLogProcessMethod - execution started on " + DateTime.Now);

                    var _dataList = await GetScheduleLogs(url, authurl, uid, pw);

                    if (_dataList != null && _dataList.Any())
                    {
                        var _data = _dataList.OrderBy(s => s.ExcutionOn).FirstOrDefault();

                        if (_data != null)
                        {
                            var _updateUrl = url.Replace("GetUnScheduledTask", "UpdateScheduleLogStatus");

                            ScheduleLogProcessTypeViewModel scheduleModel = new ScheduleLogProcessTypeViewModel
                            {
                                id = _data.ScheduleLogId,
                                processType = SchduleLogProcessTypeEnum.IsProcessing,
                                reason = "Processing",
                                errorMessage = "",
                                errorTrace = ""
                            };

                            UpdateScheduleLogStatus(_updateUrl, scheduleModel, authResult.Token);

                            // Process the data
                            ExecuteScheduleAPI(_data.ApiUrl, _data.Params, _data.MethodType, _data.ScheduleLogId, _updateUrl, authResult.Token);

                            Logger.LogResponse($"ExecuteScheduleLogProcessMethod - Api execution data against : {_data.ScheduleLogId} on " + DateTime.Now);
                        }
                    }

                    Logger.LogResponse("ExecuteScheduleLogProcessMethod - execution Completed On " + DateTime.Now);
                }
                catch (HttpRequestException e)
                {
                    // Handle any errors that occurred during the request
                    Console.WriteLine($"Request error: {e.Message}");

                    // Log the error to a daily log file
                    Logger.LogResponse($"ExecuteScheduleLogProcessMethod Request error: {e.Message}");
                }
            }
        }

        private async Task<List<ScheduleLogModel>> GetScheduleLogs(string url, string authurl, string uid, string pw)
        {
            List<ScheduleLogModel> scheduleLogModels = new List<ScheduleLogModel>();
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // Get Access token
                    var authResult = await _authService.GetAuthTokenAsync(authurl, uid, pw);
                    // Add authorization header
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.Token);

                    string apiUrl = url;

                    var content = new StringContent("", System.Text.Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    // Check if the status code is 405
                    if (response.StatusCode == System.Net.HttpStatusCode.MethodNotAllowed)
                    {
                        string errorMessage = $"Error 405: Method Not Allowed for URL: {apiUrl}";
                        Console.WriteLine(errorMessage);
                        Logger.LogResponse(errorMessage);
                        return new List<ScheduleLogModel>();
                    }

                    // Ensure the request was successful
                    response.EnsureSuccessStatusCode();

                    // Read the response content
                    string responseBody = await response.Content.ReadAsStringAsync();
                    scheduleLogModels = JsonConvert.DeserializeObject<List<ScheduleLogModel>>(responseBody);
                    return scheduleLogModels;
                }
                catch (HttpRequestException e)
                {
                    // Log the error to a daily log file
                    Logger.LogResponse($"Get API Request error: {e.Message}");
                }
            }
            return scheduleLogModels;
        }

        private void UpdateScheduleLogStatus(string _updateUrl, ScheduleLogProcessTypeViewModel scheduleModel, string token)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // Add authorization header
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    var json = JsonConvert.SerializeObject(scheduleModel);
                    var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                    // Set the headers
                    content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
                    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("*/*"));

                    Logger.LogResponse($"Sending POST request to {_updateUrl} with payload: {json}");

                    HttpResponseMessage response = client.PostAsync(_updateUrl, content).Result;

                    // Check if the status code is 405
                    if (response.StatusCode == System.Net.HttpStatusCode.MethodNotAllowed)
                    {
                        string errorMessage = $"Error 405: Method Not Allowed for URL: {_updateUrl}";
                        Console.WriteLine(errorMessage);
                        Logger.LogResponse(errorMessage);
                        return;
                    }

                    // Ensure the request was successful
                    response.EnsureSuccessStatusCode();

                    // Read the response content
                    string responseBody = response.Content.ReadAsStringAsync().Result;

                    // Log the response content to a daily log file
                    Logger.LogResponse(responseBody);
                }
                catch (HttpRequestException e)
                {
                    // Log the error to a daily log file
                    Logger.LogResponse($"Update Schedule Log Status Request error: {e.Message}");
                }

            }
        }

        private void ExecuteScheduleAPI(string _url, string param, string method, long id, string updateUrl, string token)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // Add authorization header
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    var content = new StringContent(param, System.Text.Encoding.UTF8, "application/json");

                    // Set the headers
                    content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
                    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("*/*"));

                    Logger.LogResponse($"Sending POST request to {_url} with payload: {param}");

                    HttpResponseMessage response = client.PostAsync(_url, content).Result;

                    // Check if the status code is 405
                    if (response.StatusCode == System.Net.HttpStatusCode.MethodNotAllowed)
                    {
                        string errorMessage = $"Error 405: Method Not Allowed for URL: {_url}";
                        Logger.LogResponse(errorMessage);
                        return;
                    }

                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        string errorMessage = $"Error 404: Method Not Found for URL: {_url}";
                        Logger.LogResponse(errorMessage);
                        return;
                    }

                    if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                    {
                        string _responseBody = response.Content.ReadAsStringAsync().Result;
                        string errorMessage = $"Error 400: Bad Request for URL: {_url}. Response: {_responseBody}";
                        Logger.LogResponse(errorMessage);

                        ScheduleLogProcessTypeViewModel errorModel = new ScheduleLogProcessTypeViewModel
                        {
                            id = id,
                            processType = SchduleLogProcessTypeEnum.IsError,
                            reason = "Failed",
                            errorMessage = response.ToString(),
                            errorTrace = response.ToString()
                        };
                        UpdateScheduleLogStatus(updateUrl, errorModel, token);

                        return;
                    }

                    // Ensure the request was successful
                    response.EnsureSuccessStatusCode();

                    // Read the response content
                    string responseBody = response.Content.ReadAsStringAsync().Result;

                    ScheduleLogProcessTypeViewModel scheduleModel = new ScheduleLogProcessTypeViewModel
                    {
                        id = id,
                        processType = SchduleLogProcessTypeEnum.Processed,
                        reason = responseBody,
                        errorMessage = null,
                        errorTrace = null,
                    };
                    UpdateScheduleLogStatus(updateUrl, scheduleModel, token);

                    // Log the response content to a daily log file
                    Logger.LogResponse(responseBody);
                }
                catch (HttpRequestException e)
                {
                    ScheduleLogProcessTypeViewModel scheduleModel = new ScheduleLogProcessTypeViewModel
                    {
                        id = id,
                        processType = SchduleLogProcessTypeEnum.IsError,
                        reason = "Failed",
                        errorMessage = e.Message.ToString(),
                        errorTrace = e.InnerException.ToString()
                    };
                    UpdateScheduleLogStatus(updateUrl, scheduleModel, token);

                    // Log the error to a daily log file
                    Logger.LogResponse($"Execute Method Failed: Id : {id}, Log : {e.Message}");
                }

            }
        }
    }
}

