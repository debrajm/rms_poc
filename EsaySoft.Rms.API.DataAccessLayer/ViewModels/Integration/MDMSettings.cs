namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Integration
{
    public class MDMSettings
    {
        public string TokenUrl { get; set; } = string.Empty;
        public string BaseUrl { get; set; } = string.Empty;
        public CredentialSettings? Credentials { get; set; }
        public Dictionary<string, JobSettings>? Jobs { get; set; }
    }
    public class CredentialSettings
    {
        public string UserId { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
    public class JobSettings
    {
        public bool Enabled { get; set; }
        public int IntervalInMinutes { get; set; }
    }
}
