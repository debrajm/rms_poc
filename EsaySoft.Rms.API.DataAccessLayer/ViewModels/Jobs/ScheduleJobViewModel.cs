using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using System.Text.Json.Serialization;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs
{
    public class ScheduleJobViewModel : BaseModel
    {
        public int JobId { get; set; }
        public string? JobType { get; set; } //= "GenerateBills";
        public string? ParametersJson { get; set; }
        public string? Status { get; set; } //= JobStatus.Pending;
        public int? TotalItems { get; set; }  // Changed to nullable
        public int? ProcessedItems { get; set; }  // Changed to nullable
        public int? FailedItems { get; set; }  // Changed to nullable
        public string? ErrorMessage { get; set; }
        public string? OutputPath { get; set; }
        public DateTime? StartedOn { get; set; }
        public DateTime? CompletedOn { get; set; }
    }

    public class BillGenerationRequestModel
    {
        public long BillGroupId { get; set; }
        public int FinYearId { get; set; }
        public int FinYearDetailId { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string? Createdby { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public string? JobType { get; set; }
        public int? AdminHierarchyId { get; set; }
    }

    public class BillJobParameters
    {
        public long BillGroupId { get; set; }
        public int FinYearId { get; set; }
        public int FinYearDetailId { get; set; }
        public int? AdminHierarchyId { get; set; }
        public string? FileStoragePath { get; set; }
        public string? ContentRootPath { get; set; }
        public string? JobType { get; set; }
    }

    public class ScheduleJobViewModelV2
    {
        public int JobId { get; set; }
        public string? Status { get; set; } //= JobStatus.Pending;
        public string? ErrorMessage { get; set; }
        public string? OutputPath { get; set; }
        public string? FileName { get; set; }
        public Dictionary<string, string> Files { get; set; } = new();
    }
}
