namespace TaskScheduler.Models
{
    public class ScheduleLogProcessTypeViewModel
    {
        public long id { get; set; }
        public SchduleLogProcessTypeEnum processType { get; set; }
        public string? reason { get; set; }
        public string? errorMessage { get; set; }
        public string? errorTrace { get; set; }
    }

    public enum SchduleLogProcessTypeEnum
    {
        IsProcessing = 1,
        Processed = 2,
        IsDiscarded = 3,
        IsError = 4
    }
}
