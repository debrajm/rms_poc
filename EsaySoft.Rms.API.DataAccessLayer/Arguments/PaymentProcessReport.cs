namespace EsaySoft.Rms.API.DataAccessLayer.Arguments
{
    public class PaymentProcessReport : BaseSearchShortParams
    {
        public int? FinYearDetailId { get; set; }
        public List<int>? DivisionIds { get; set; }
        public List<int>? SubDivisionIds { get; set; }
        public List<string>? ModeOfPayments { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? ConsumerId { get; set; }
        public string? ConsumerNo { get; set; }
        public List<int>? AdminHierarchyIds { get; set; }
    }

    public class PaymentCancellationReport : BaseSearchShortParams
    {
        public int? FinYearDetailId { get; set; }
        public List<int>? DivisionIds { get; set; }
        public List<int>? SubDivisionIds { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? TariffCategoryId { get; set; }
        public List<int>? AdminHierarchyIds { get; set; }
    }

    public class PaymentReport : BaseSearchShortParams
    {
        public int? FinYearDetailId { get; set; }
        public List<int>? AdminHierarchyIds { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public List<int>? TariffCategoryIds { get; set; }
    }
}
