namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class BillingSummaryReport
    {
        public string? Month { get; set; }
        public string? Year { get; set; }
        public string? ParentAdminHierarchy { get; set; }
        public string? AdminHierarchy { get; set; }
        public string? Tariff { get; set; }
        public string? BillingGroup { get; set; }
        public string? BillBasis { get; set; }

        public int? NumberOfBills { get; set; }
        public decimal? UnitBilled { get; set; }
        public decimal? ECAmount { get; set; }
        public decimal? MTax { get; set; }
        public decimal? VAT { get; set; }
        public decimal? RebateAmount { get; set; }
        public decimal? TotalBillAmount { get; set; }
    }

    public class BillingSummaryDetails
    {
        public int? NumberOfBills { get; set; }
        public decimal? UnitBilled { get; set; }
        public decimal? ECAmount { get; set; }
        public decimal? MTax { get; set; }
        public decimal? VAT { get; set; }
        public decimal? RebateAmount { get; set; }
        public decimal? TotalBillAmount { get; set; }
    }

    public class BillingSummaryReport2
    {
        public string? Month { get; set; }
        public string? Year { get; set; }
        public string? ParentAdminHierarchy { get; set; }
        public string? AdminHierarchy { get; set; }
        public string? Tariff { get; set; }
        public string? BillingGroup { get; set; }
        public NumberOfBillGenerated NumberOfBillGenerated { get; set; } = new();
    }

    public class NumberOfBillGenerated
    {
        public BillingSummaryDetails Actual { get; set; } = new();
        public BillingSummaryDetails Average { get; set; } = new();
        public BillingSummaryDetails Total { get; set; } = new();
    }

    public class BillingSummaryReport3
    {
        public string? ParentCaption { get; set; }
        public string? ChildCaption { get; set; }
        public List<BillingSummaryReport2>? Data { get; set; }
    }
}
