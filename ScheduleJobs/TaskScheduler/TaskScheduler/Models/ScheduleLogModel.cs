namespace TaskScheduler.Models
{
    public class ScheduleLogModel
    {
        public long ScheduleLogId { get; set; }
        public int CustomerId { get; set; }
        public string ApiUrl { get; set; }
        public string MethodType { get; set; }
        public string Params { get; set; }
        public string ResultData { get; set; }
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
        public int ProcessTypeId { get; set; }
        public string Processdescription { get; set; }
        public List<long>? Billinggroupids { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }
}
