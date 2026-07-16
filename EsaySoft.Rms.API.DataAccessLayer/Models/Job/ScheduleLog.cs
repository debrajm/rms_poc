using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Job
{
    public class ScheduleLog : BaseEntity
    {
        public long ScheduleLogId { get; set; }
        public int CustomerId { get; set; }
        public string ApiUrl { get; set; } = string.Empty;
        public string MethodType { get; set; } = string.Empty;
        public string Params { get; set; } = string.Empty;
        public string? ResultData { get; set; }
        public bool IsProcessed { get; set; }
        public DateTime ExcutionOn { get; set; }
        public DateTime? ProcessedOn { get; set; }
        public bool IsProcessing { get; set; }
        public bool IsError { get; set; }
        public bool IsDiscarded { get; set; }
        public string? LogMessage { get; set; }
        public string? Reason { get; set; }
        public string? ErrorLogTrace { get; set; }
        public string? PostCompleteNotifyParams { get; set; }
        public long? ParentScheduleLogId { get; set; }
        public long ProcessCraetionDetailId { get; set; }
        public int Priority { get; set; }

        public virtual Processcreationdetail? Processcreationdetail { get; set; }
    }
}
