namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs
{
    public class APIAuthSettings
    {
        public string UserAuthenticationUrl { get; set; } = default!;
        public string APIUrl { get; set; } = default!;
        public APICredentials Credentials { get; set; } = new APICredentials();
    }

    public class APICredentials
    {
        public string UserId { get; set; } = default!;
        public string Password { get; set; } = default!;
    }

    public class APIDataResponse
    {
        public string? success { get; set; }
        public string? message { get; set; }
        public dynamic? data { get; set; }
    }
}
