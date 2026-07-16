namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView
{
    public class BillingStatusReportSummaryViewModel
    {
        public string? ParentCaption { get; set; }
        public string? ChildCaption { get; set; }
        public List<BillingStatusReportViewModel>? Data { get; set; }
    }
    public class BillingStatusReportViewModel
    {
        public string? Year { get; set; }
        public string? Month { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? ParentAdminHierarchy { get; set; }
        public string? AdminHierarchy { get; set; }
        public string? TariffCategory { get; set; }
        public BillDetail? Actual { get; set; }
        public BillDetail? Average { get; set; }
        public BillDetail? Total { get; set; }
    }

    public class BillDetail
    {
        public int NumberOfBill { get; set; }  
        public decimal UnitBilled { get; set; }  
        public decimal AmountBilled { get; set; }    
    }
}
