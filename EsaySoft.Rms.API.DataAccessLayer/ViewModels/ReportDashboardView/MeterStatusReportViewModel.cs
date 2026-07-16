using EsaySoft.Rms.API.DataAccessLayer.Arguments;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView
{
    public class MeterStatusSummaryViewModel
    {
        public string? ParentCaption { get; set; }
        public string? ChildCaption { get; set; }
        public List<MeterStatusDataSummaryViewModel>? Data { get; set; }
    }

    public class MeterStatusDataSummaryViewModel
    {
        public string? Year { get; set; }
        public string? Month { get; set; }
        public int? ParentAdminHierarchyId { get; set; }
        public string? ParentAdminHierarchy { get; set; }
        public int? AdminHierarchyId { get; set; }
        public string? AdminHierarchy { get; set; }
        public int? TariffCategoryId { get; set; }
        public string? TariffCategory { get; set; }
        public int? ActiveMeter { get; set; }
        public int? DefaultyMeter { get; set; }
        public int? TotalMeter { get; set; }
        public int? MonthNo { get; set; }

    }

    public class MeterStatusDetailFilter : BaseSearchShortParams
    {
        public int? MeterStatus { get; set; }
        public string? Year { get; set; }
        public string? Month { get; set; }
        public int? FinYearDetailId { get; set; }
        public int? TariffCategoryId { get; set; }
        public int AdminHierarchyId { get; set; }
    }
    public class MeterStatusDetailViewModel
    {
        public string? ParentAdminHierarchy { get; set; }
        public string? AdminHierarchy { get; set; }
        public int AdminHierarchyId { get; set; }
        public long? ConsumerId { get; set; }
        public string? Prvconsumerid { get; set; }
        public string? ConsumerName { get; set; }
        public string? ConsumerNo { get; set; }
        public string? TariffCategory { get; set; }
        public string? MeterId { get; set; }
        public string? Month { get; set; }
        public string? Year { get; set; }
        public string? MeterStatus { get; set; }
        public int? MeterStatudId { get; set; }

    }
}
