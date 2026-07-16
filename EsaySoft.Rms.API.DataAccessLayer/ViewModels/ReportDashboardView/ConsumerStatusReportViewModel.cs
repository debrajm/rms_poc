using EsaySoft.Rms.API.DataAccessLayer.Arguments;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView
{
    public class ConsumerStatusSummaryViewModel
    {
        public string? ParentCaption { get; set; }
        public string? ChildCaption { get; set; }
        public  List<ConsumerStatusDataSummaryViewModel>? Data { get; set; }
    }

    public class ConsumerStatusDataSummaryViewModel
    {
        public string? Year { get; set; }
        public string? Month { get; set; }
        public int? FinYearId { get; set; }
        public int? FinYearDetailId { get; set; }
        public int? ParentAdminHierarchyId { get; set; }
        public string? ParentAdminHierarchy { get; set; }
        public int? AdminHierarchyId { get; set; }
        public string? AdminHierarchy { get; set; }
        public int? TariffCategoryId { get; set; }
        public string? TariffCategory { get; set; }
        public int? ActiveConsumer { get; set; }
        public int? TemporaryDisconnected { get; set; }
        public int? PermanentDisconnected { get; set; }
        public int? TotalConsumer { get; set; }

    }

    public class ConsumerStatusDetailFilter : DetailReportParam
    {
        public int ConsumerStatus { get; set; }
    }
    public class ConsumerStatusDetailViewModel
    {
        public DateTime ServiceStartDate { get; set; }
        public string? ConsumerNo { get; set; }
        public string? ConsumerName { get; set; }
        public string? ConsumerStatus { get; set; }
    }
}
