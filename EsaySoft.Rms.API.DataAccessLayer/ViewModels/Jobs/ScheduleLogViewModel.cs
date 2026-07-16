using EsaySoft.Rms.API.DataAccessLayer.Arguments;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs
{
    public class ScheduleLogViewModel
    {
        public long ScheduleLogId { get; set; }
        public int CustomerId { get; set; }
        public string ApiUrl { get; set; } = string.Empty;
        public string MethodType { get; set; } = string.Empty;
        public string Params { get; set; } = string.Empty;
        public string ResultData { get; set; } = string.Empty;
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
        public string Processdescription { get; set; } = string.Empty;
        public long? Billinggroupids { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public int? FinyearId { get; set; }
        public int? BillMonthId { get; set; }
    }

    public class BillGenerationScheduleParam : BaseSearchShortParams
    {
        public int adminHierarchyId { get; set; }
        public int billYear { get; set; }
        public int? billMonthId { get; set; }
        public string billMonth { get; set; } = string.Empty;
        public int billingGroupId { get; set; }
        public int meterReadingYear { get; set; }
        public int meterReadingMonth { get; set; }
        public int? consumerId { get; set; }
        public int? finyeardetailId { get; set; }
        public int? billingCycleId { get;set; }
        public string? consumerNo { get; set; }
        public string? utilityType { get; set; }
        public int? periodTypeId { get; set; }
    }

    public enum SchduleLogProcessTypeEnum
    {
        IsProcessing = 1,
        Processed = 2,
        IsDiscarded = 3,
        IsError = 4
    }

    public class ScheduleLogProcessTypeViewModel
    {
        public long Id { get; set; }
        public SchduleLogProcessTypeEnum ProcessType { get; set; }
        public string? Reason { get; set; }
        public string? ErrorMessage { get; set; }
        public string? ErrorTrace { get; set; }
    }

    public class  BillSummaryInfoSearchparam : BaseSearchShortParams
    {
        public int FinyearDetailid { get; set; }
        public int AdminHierarchyId { get; set; }
    }
}
