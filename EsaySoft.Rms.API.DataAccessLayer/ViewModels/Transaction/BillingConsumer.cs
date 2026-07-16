namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class BillingConsumer
    {
        public long Consumerid { get; set; }
        public string? ConsumerNo { get; set; }
        public string? Prvconsumerid { get; set; }
        public string? Consumername { get; set; }
        public decimal Lastmonthreading { get; set; }
        public decimal Currentmonthreading { get; set; }
        public decimal Unitconsumed { get; set; }
        public string? Billinggroup { get; set; }
        public string? Billingfrequency { get; set; }
        public string? Status { get; set; }
        public decimal Billamount { get; set; }
        public long? Refid { get; set; }
        public string? YearMonth { get; set; }
        public string? TariffCategoryDesc { get; set; }
        public int TotalRowNo { get; set; }
        public decimal Rebateamount { get; set; }
        public string? MeterId { get; set; }
        public decimal ArrearAmount { get; set; }
        public decimal PayableAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal SubsidyAmount { get; set; }
        public long? BillingGroupId { get; set; }
        public string? BillingGroupSysCode { get; set; }
    }
}
