using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using System.Text.Json.Serialization;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class UnbilledReport
    {
        public string? BillMonth { get; set; }
        public string? BillYear { get; set; }
        //public string? Division { get; set; }
        //public string? Subdivision { get; set; }
        public string? AdminOffice { get; set; }
        public string? Tariff { get; set; }
        public List<UnbilledDetailReport>? Details { get; set; }
    }

    public class UnbilledSummaryReportViewModel
    {
        public string? ParentCaption { get; set; }
        public string? ChildCaption { get; set; }
        public List<UnbilledSummaryReport>? Data { get; set; }
    }
    public class UnbilledSummaryReport
    {
        public string? BillMonth { get; set; }
        public string? BillYear { get; set; }
        public int? FinYearId { get; set; }
        public int? FinYearDetailId { get; set; }
        public int? ParentAdminHierarchyId { get; set; }
        public string? ParentAdminHierarchy { get; set; }
        public int? AdminHierarchyId { get; set; }
        public string? AdminHierarchy { get; set; }
        public int? Tariffcategoryid { get; set; }
        public string? Tariff { get; set; }
        public long? UnbilledCount { get; set; }
    }

    public class UnbilledDetailReport
    {
        public string? ConsumerNo { get; set; }
        public string? FullName { get; set; }
        public string? MeterSerialNumber { get; set; }
        public string? MeterStatus { get; set; }
        public decimal? CurrentMeterReading { get; set; }
        public DateTime? CurrentMeterReadingDate { get; set; }
        public DateTime? LastMeterReadingDate { get; set; }
        public DateTime? LastBillDate { get; set; }
        public string? Remarks { get; set; }
        public string? BillMonth { get; set; }
        public string? BillYear { get; set; }
        public string? AdminOffice { get; set; }
        public int? AdminOfficeId { get; set; }              
        public string? Tariff { get; set; }
    }
}
