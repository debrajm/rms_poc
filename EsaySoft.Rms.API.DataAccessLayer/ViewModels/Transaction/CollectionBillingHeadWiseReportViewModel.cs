using System.Text.Json.Serialization;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class CollectionBillingHeadWiseReportViewModel
    {
        public string? PaymentMonth { get; set; }
        public string? PaymentYear { get; set; }
        public string? ParentCaption { get; set; }
        public string? ChildCaption { get; set; }
        public string? Tariff { get; set; }
        public List<CollectionBillingHeadWiseDetailReportViewModel>? Details { get; set; }
    }

    public class CollectionBillingHeadWiseSummaryReport
    {
        public string? ParentCaption { get; set; }
        public string? ChildCaption { get; set; }
        public List<CollectionBillingHeadWiseSummaryReportViewModel>? Data { get; set; }
    }

    public class CollectionBillingHeadWiseSummaryReportViewModel
    {
        public string? PaymentYear { get; set; }
        public string? PaymentMonth { get; set; }
        public int? ParentAdminHierarchyId { get; set; }
        public string? ParentAdminHierarchy { get; set; }
        public int? AdminHierarchyId { get; set; }
        public string? AdminHierarchy { get; set; }
        public string? Tariff { get; set; }
        public decimal? ECAmount { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? RebateAmount { get; set; }
        public decimal? AdvanceAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public int TariffCategoryId { get; set; }
        public int? FinYearId { get; set; }
        public int? FinYearDetailId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class CollectionBillingHeadWiseDetailReportViewModel
    {
        [JsonIgnore]
        public string? PaymentMonth { get; set; }
        [JsonIgnore]
        public string? PaymentYear { get; set; }
        [JsonIgnore]
        public string? ParentAdminHierarchy { get; set; }
        [JsonIgnore]
        public string? AdminHierarchy { get; set; }
        [JsonIgnore]
        public string? Tariff { get; set; }

        public string? ConsumerNo { get; set; }
        public string? Fullname { get; set; }
        public string? PaymentReceiptNo { get; set; }
        public DateTime? Paymentcollectiondate { get; set; }
        public string? Paymentmode { get; set; }
        public int PaymentReceiptCount { get; set; }
        public decimal? ECAmount { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? RebateAmount { get; set; }
        public decimal? AdvanceAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? BillYear { get; set; }
        public string? BillMonth { get; set; }
        public long? BillNo { get; set; }
    }
}
