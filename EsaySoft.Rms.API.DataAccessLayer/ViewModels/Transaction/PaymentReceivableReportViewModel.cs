namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction
{
    public class PaymentReceivableReportViewModel
    {
        public int DivisionId { get; set; }
        public string? DivisionSysCode { get; set; }
        public string? DivisionShortDesc { get; set; }
        public int? SubDivisionId { get; set; }
        public string? SubDivisionSysCode { get; set; }
        public string? SubDivisionShortDesc { get; set; }
        public int BillingGroupId { get; set; }
        public string? BillingGroupCode { get; set; }
        public string? BillingGroupDesc { get; set; }
        public string? TariffComponentSysCode { get; set; }
        public string? TariffComponentShortDesc { get; set; }
        public decimal TotalPayble { get; set; }
        public decimal TotalReceivable { get; set; }
        public int Precedenceno { get; set; }
        public int? FinyrId { get; set; }
        public int? FinyrMonthId { get; set; }

    }

    public class PaymentReceivableConsumerWiseReportViewModel
    {
        public int DivisionId { get; set; }
        public string? DivisionSysCode { get; set; }
        public string? DivisionShortDesc { get; set; }
        public int? SubDivisionId { get; set; }
        public string? SubDivisionSysCode { get; set; }
        public string? SubDivisionShortDesc { get; set; }
        public int BillingGroupId { get; set; }
        public string? BillingGroupCode { get; set; }
        public string? BillingGroupDesc { get; set; }
        public string? TariffComponentSysCode { get; set; }
        public string? TariffComponentShortDesc { get; set; }
        public decimal TotalPayble { get; set; }
        public decimal TotalReceivable { get; set; }
        public int Precedenceno { get; set; }
        public string? ConsumerName { get; set; }

    }

    public class BillPaymentSummaryReportViewModel
    {
        public int? RegionId { get; set; }
        public string? RegionDesc { get; set; }
        public int? CircleId { get; set; }
        public string? CircleDesc { get; set; }
        public int? DivisionId { get; set; }
        public string? DivisionDesc { get; set; }
        public int? SubDivisionId { get; set; }
        public string? SubDivisionDesc { get; set; }
        public int? TotalConsumers { get; set; }
        public int? TotalConsumersBilled { get; set; }
        public decimal? TotalBilledAmount { get; set; }
        public decimal? ComponentBilledAmount { get; set; }
        public int? TotalConsumersPaid { get; set; }
        public decimal? TotalReceivedAmount { get; set; }
        public decimal? ComponentReceivedAmount { get; set; }
        public long? TariffComponentId { get; set; }
        public string? TariffComponentDesc { get; set; }
    }

    public class ConsumerWiseBillPaymentReportViewModel
    {
        public int? RegionId { get; set; }
        public string? RegionDesc { get; set; }
        public int? CircleId { get; set; }
        public string? CircleDesc { get; set; }
        public int? DivisionId { get; set; }
        public string? DivisionDesc { get; set; }
        public int? SubDivisionId { get; set; }
        public string? SubDivisionDesc { get; set; }
        public int? ConsumerId { get; set; }
        public string? PrvConsumerId { get; set; }
        public string? ConsumerFullName { get; set; }
        public long? BillNo { get; set; }
        public string? TariffCode { get; set; }
        public string? MSN { get; set; }
        public decimal? ComponentPaidAmt { get; set; }
        public decimal? ComponentAmt { get; set; }
        public decimal? ComponentDueAmt { get; set; }
        public decimal? AdjustedAmt { get; set; }
        public long? ComponentId { get; set; }
        public string? ComponentName { get; set; }
        public int Precedence { get; set; }
        public DateTime CollectionDate { get; set; }
        public int? FinYrId { get; set; }
        public int? FinYrMonthId { get; set; }
    }
}
