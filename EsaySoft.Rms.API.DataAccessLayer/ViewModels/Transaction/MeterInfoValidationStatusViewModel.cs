namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class MeterInfoValidationStatusViewModel
    {
        public int TotalRecord { get; set; }
        public int ValidRecord { get; set; }
        public int InValidRecord { get; set; }
    }
    public class MeterValidationInfoViewModel
    {
        public string? Id { get; set; }
        public string? MSN { get; set; }
        public string? LogType { get; set; }
        public string? ApplicationName { get; set; }
        public long UserId { get; set; }
        public string? ProcessInfo { get; set; }
        public string? LogMessage { get; set; }
        public string? LogTrace { get; set; }
        public DateTime? CreatedOn { get; set; }
    }
}
