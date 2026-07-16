using System.Text.Json.Serialization;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class PaymentCancellationReportViewModel
    {
        public string? PaymentMonth { get; set; }
        public string? PaymentYear { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? ParentCaption { get; set; }
        public string? ChildCaption { get; set; }
        public string? Tariff { get; set; }
        public string? BillYear { get; set; }
        public string? BillMonth { get; set; }
        public List<PaymentCancellationDetailViewModel>? Details { get; set; }
    }

    public class PaymentCancellationSummaryReportViewModel
    {
        public string? ParentCaption { get; set; }
        public string? ChildCaption { get; set; }
        public List<PaymentCancellationSummaryViewModel>? Data { get; set; }
    }

    public class PaymentCancellationSummaryViewModel
    {
        public string? Month { get; set; }
        public int? Year { get; set; }
        public int? ParentAdminHierarchyId { get; set; }
        public string? ParentAdminHierarchy { get; set; }
        public int? AdminHierarchyId { get; set; }
        public string? AdminHierarchy { get; set; }
        public string? Tariff { get; set; }
        public int? BillCancelledCount { get; set; }
        public int Tariffcategoryid { get; set; }
        public int? FinYearId { get; set; }
        public int? FinYearDetailId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class PaymentCancellationDetailViewModel 
    {
        public string? ConsumerNo { get; set; }
        public string? FullName { get; set; }
        public string? PaymentReceiptNo { get; set; }
        public DateTime? PaymentCollectionDate { get; set; }
        
        public decimal? BillAmount { get; set; }
        public string? PaymentMode { get; set; }
        public decimal? PaidAmount { get; set; }
        public DateTime? PaymentCancellationDate { get; set; }
        public string? CancelReason { get; set; }

        [JsonIgnore]
        public string? PaymentMonth { get; set; }
        [JsonIgnore]
        public string? PaymentYear { get; set; }
        [JsonIgnore]
        public DateTime? FromDate { get; set; }
        [JsonIgnore]
        public DateTime? ToDate { get; set; }
        [JsonIgnore]
        public string? ParentAdminHierarchy { get; set; }
        [JsonIgnore]
        public string? AdminHierarchy { get; set; }
        [JsonIgnore]
        public string? Tariff { get; set; }
        [JsonIgnore]
        public string? BillYear { get; set; }
        [JsonIgnore]
        public string? BillMonth { get; set; }
    }
}
