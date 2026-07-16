namespace EsaySoft.Rms.API.Service.IService.Job
{
    public interface IAPIIntegrationService
    {
        /// <summary>
        /// Ensures a valid access token is available and returns it.
        /// </summary>
        Task<string?> GetAccessTokenAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Invokes the specified API url (absolute or relative to RMS API URL) using given HTTP method.
        /// Body (if provided) is serialized to JSON. Returns the HttpResponseMessage for the caller to inspect.
        /// </summary>
        Task<dynamic> InvokeAsync(string apiUrl, string apiMethod, object? body = null, CancellationToken cancellationToken = default);
    }
}
