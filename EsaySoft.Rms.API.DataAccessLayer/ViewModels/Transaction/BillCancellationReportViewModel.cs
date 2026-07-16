using EsaySoft.Rms.API.DataAccessLayer.Arguments;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class BillCancelReportProcess : BaseSearchShortParams
    {
        public int? FinYearDetailId { get; set; }
        public List<int>? DivisionIds { get; set; }
        public List<int>? SubDivisionIds { get; set; }
        public List<int>? TariffCategoryIds { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public List<int>? AdminHierarchyIds { get; set; }
    }

    public class BillCancellationReport
    {
        public string? ParentCaption { get; set; }
        public string? ChildCaption { get; set; }
        public List<BillCancellationReportViewModel>? Data { get; set; }
    }

    public class BillCancellationReportViewModel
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
        public int? TotalBillCancelled { get; set; }
    }
    public class BillCancellationDetailReportViewModel
    {
        public string? ConsumerNo { get; set; }
        public string? ConsumerName { get; set; }
        public string? Address { get; set; }
        public string? MeterId { get; set; }
        public DateTime? BillDate { get; set; }
        public DateTime? BillCancellationDate { get; set; }
        public decimal? FinalReading { get; set; }
        public decimal? UnitConsumed { get; set; }
        public decimal? BillAmount { get; set; } 
        public string? CancelReason { get; set; }
        
    }

    public class BillCancellationFilterModel : BaseSearchShortParams
    {
        public List<long?>? RefIds { get; set; }
        
    }
}
