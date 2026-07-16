using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Job
{
    public class ScheduleJob : BaseEntity
    {
        public int JobId { get; set; }
        public string? JobType { get; set; } //= "GenerateBills";
        public string? ParametersJson { get; set; } //= string.Empty;
        public string? Status { get; set; } //= JobStatus.Pending;
        public int TotalItems { get; set; }
        public int ProcessedItems { get; set; }
        public string? ErrorMessage { get; set; }
        public string? OutputPath { get; set; } // e.g. container/folder or filesystem path
        //public DateTime CreatedOn { get; set; } //= DateTimeOffset.UtcNow;
        public DateTime? StartedOn { get; set; }
        public DateTime? CompletedOn { get; set; }
    }
}
