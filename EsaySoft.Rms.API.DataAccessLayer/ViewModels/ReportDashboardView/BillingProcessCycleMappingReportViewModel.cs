using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView
{
    public class BillingProcessCycleMappingReportViewModel
    {
        public int? FinYearId { get; set; }
        public int? FinYearDetailId { get; set; }
        public string? Year { get; set; }
        public string? Month { get; set; }
        public int? ParentAdminHierarchyId { get; set; }
        public string? ParentAdminHierarchy { get; set; }
        public int? AdminHierarchyId { get; set; }
        public string? AdminHierarchy { get; set; }
        public long BillingGroupId { get; set; }
        public string? Billinggroupsyscode { get; set; }
        public string? Billinggroupshortdesc { get; set; }
        //public int? TariffCategoryId { get; set; }
        //public string? TariffCategory { get; set; }
        public string? ProcessName { get; set; }
        public int? StartDay { get; set; }
        public TimeOnly? StartTime { get; set; }
        public int? CuttoffDay { get; set; }
        public int? TotalConsumerCount { get; set; }
        public int? GroupWiseTotalConsumerCount { get; set; }
        public int? ConsolidatedTotal { get; set; }

    }

    public class BillingCycleMapping
    {
        public string? ParentCaption { get; set; }
        public string? ChildCaption { get; set; }
        public List<BillingCycleMappingOutput>? Data { get; set; }
    }

    public class BillingCycleMappingOutput
    {
        public List<BillingProcessCycleMappingReportViewModel>? RecordList { get; set; }
        public List<BillingGroupSummary>? GroupWiseTotal { get; set; }
        public int? ConsolidatedTotal { get; set; }

    }

    public class BillingGroupSummary
    {
        public long BillingGroupId { get; set; }
        public string? BillingGroupName { get; set; }
        public int TotalConsumerCount { get; set; }
    }

    public class BillingGroupFilter : SummaryReportParam
    {
        public List<long>? BillingGroupIds { get; set; }
    }
}
