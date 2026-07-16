namespace EsaySoft.Rms.API.DataAccessLayer.Arguments
{
    public class BillingSummaryReportParams : BaseSearchShortParams
    {
        public int? FinYearDetailId { get; set; }
        public List<int>? AdminHierarchyIds { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public List<int>? TariffCategoryIds { get; set; }
        public List<long>? BillingGroupIds { get; set; }
    }
}
