namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class ErrorLogInfoViewModel
    {
        public string? Id { get; set; }
        public string? LogType { get; set; } = string.Empty;
        public string? ApplicationName { get; set; } = string.Empty;
        public long UserId { get; set; }
        public string? ProcessInfo { get; set; } = string.Empty;
        public string? LogMessage { get; set; } = string.Empty;
        public string? LogTrace { get; set; } = string.Empty;
        public bool? IsArchived { get; set; }
    }
}
