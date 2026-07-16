using EsaySoft.Rms.API.DataAccessLayer.Arguments;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView
{
    public class MeterReadingSummaryReportFilter : SummaryReportDateParam
    {
        public List<string>? ManufactureNames { get; set; }
    }

    public class MeterReadingReportViewModel
    {
        public string? ParentCaption { get; set; }
        public string? ChildCaption { get; set; }
        public List<MeterReadingDataReportViewModel>? Data { get; set; }
    }

    public class MeterReadingDataReportViewModel
    {
        public int? FinYearId { get; set; }
        public int? FinYearDetailId { get; set; }
        public string? Year { get; set; }
        public string? Month { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? ParentAdminHierarchyId { get; set; }
        public string? ParentAdminHierarchy { get; set; }
        public int? AdminHierarchyId { get; set; }
        public string? AdminHierarchy { get; set; }
        public int? TariffCategoryId { get; set; }
        public string? TariffCategory { get; set; }
        public int? TotalActiveMeter { get; set; }
        public int? TotalMeterReadingReceived { get; set; }
        public int? TotalMeterReadingNotReceived { get; set; }
        public decimal? TotalPercentageReceived { get; set; }

    }

    public class MeterReadingDetailFilter : DetailReportDateParam
    {
        public bool IsMeterReadingReceived { get; set; }
        public List<string>? ManufactureNames { get; set; }
    }
    public class MeterReadingDetailViewModel
    {
        public string? MeterId { get; set; }
        public string? MeterMake { get; set; }
        public string? CommunicationType { get; set; }
        public DateTime? MeterReadingDate { get; set; }
        public decimal? MeterCurrentReading { get; set; }
        public string? MeterStatus { get; set; }
    }

    public class MeterDetailsV1
    {
        public int? MeterType { get; set; }
        public string? MeterTypeName { get; set; }
        public string? Metermanufacturename { get; set; }
        public int? Phase { get; set; }
        public string? PhaseDesc { get; set; }

    }
}
